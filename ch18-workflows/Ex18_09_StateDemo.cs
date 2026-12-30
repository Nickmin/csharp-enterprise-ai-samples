// 예제 18-9 · 상태 창고에 넣고 꺼내기
// 책: 18-05. 워크플로 상태 관리
using Microsoft.Agents.AI.Workflows;

namespace BookSamples.Ch18;

static class Docs { public const string Scope = "docs"; }

// 문서 읽기: 원문은 창고에, 메시지는 번호표만
internal sealed class ReadToStateExecutor() : Executor<string, string>("Read")
{
    public override async ValueTask<string> HandleAsync(
        string path, IWorkflowContext context, CancellationToken ct = default)
    {
        string key = Path.GetFileNameWithoutExtension(path);
        string text = await File.ReadAllTextAsync(path, ct);
        await context.QueueStateUpdateAsync(key, text, scopeName: Docs.Scope, ct);
        return key;                                     // 번호표
    }
}

// 항목 추출: 번호표로 원문을 꺼낸다
internal sealed class ExtractFromStateExecutor() : Executor<string, NoticeItems>("Extract")
{
    public override async ValueTask<NoticeItems> HandleAsync(
        string key, IWorkflowContext context, CancellationToken ct = default)
    {
        string? text = await context.ReadStateAsync<string>(key, scopeName: Docs.Scope, ct);
        return NoticeParser.Parse(key, text ?? "");
    }
}

// 책에는 이름만 나오는 부분: 예제 18-1의 ExtractExecutor와 같은 규칙으로 '라벨 : 값' 줄을 뽑는다
internal static class NoticeParser
{
    public static NoticeItems Parse(string fileName, string text) => new(fileName, text.Split('\n')
        .Select(line => (Line: line, At: line.IndexOf(':')))
        .Where(found => found.At > 0)
        .ToDictionary(found => found.Line[..found.At].Trim(), found => found.Line[(found.At + 1)..].Trim()));
}

internal static class Ex18_09
{
    public static async Task RunAsync()
    {
        var read = new ReadToStateExecutor();
        var extract = new ExtractFromStateExecutor();
        var check = new CheckExecutor();
        Workflow workflow = new WorkflowBuilder(read)
            .AddEdge(read, extract)
            .AddEdge(extract, check)
            .WithOutputFrom(check)
            .Build();

        await using Run run = await InProcessExecution.RunAsync(workflow, "data/notice-01.txt");
        foreach (WorkflowEvent evt in run.NewEvents)
        {
            if (evt is ExecutorCompletedEvent { Data: string ticket } done)
                Console.WriteLine($"{done.ExecutorId}가 건넨 메시지(번호표): {ticket}");
            else if (evt is WorkflowOutputEvent output)
                Console.WriteLine($"[출력] {output.Data}");
            else if (evt is WorkflowErrorEvent error)
                Console.WriteLine($"[오류] {error.Exception}");
        }
    }
}
