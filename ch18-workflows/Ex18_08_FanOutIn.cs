// 예제 18-8 · 여러 실행기에 나눠 주고 모두 끝나면 모으기
// 책: 18-04. 조건 분기와 병렬 처리
// AI 서버는 필요 없다. ZIP을 만드는 대신, 어느 변환기가 무엇을 맡았는지 모아서 보여 준다
using Microsoft.Agents.AI.Workflows;

namespace BookSamples.Ch18;

public sealed record Batch(string[] Files);
public sealed record Converted(string Worker, string[] Files);

internal static class Ex18_08
{
    public static async Task RunAsync()
    {
        var split = new SplitExecutor();        // 작업 묶음을 받아 각 변환기에 보낸다
        ExecutorBinding[] workers = [new ConvertExecutor("C1"), new ConvertExecutor("C2"),
                                     new ConvertExecutor("C3")];
        var merge = new MergeExecutor();        // 모든 결과가 모이면 ZIP을 만든다

        Workflow workflow = new WorkflowBuilder(split)
            .AddFanOutEdge(split, workers)               // 동시에 보내기
            .AddFanInBarrierEdge(workers, merge)          // 모두 끝날 때까지 기다렸다 모으기
            .WithOutputFrom(merge)
            .Build();

        string[] files = [.. Enumerable.Range(1, 7).Select(i => $"notice-{i:00}")];
        await using Run run = await InProcessExecution.RunAsync(workflow, files);
        foreach (WorkflowEvent evt in run.NewEvents)
        {
            if (evt is WorkflowOutputEvent output) Console.WriteLine(output.Data);
            else if (evt is WorkflowErrorEvent error) Console.WriteLine($"[오류] {error.Exception}");
        }
    }
}

// 책에는 이름만 나오는 세 실행기
internal sealed class SplitExecutor() : Executor<string[], Batch>("Split")
{
    public override ValueTask<Batch> HandleAsync(
        string[] files, IWorkflowContext context, CancellationToken ct = default)
        => ValueTask.FromResult(new Batch(files));   // 모든 변환기가 같은 묶음을 받는다
}

internal sealed class ConvertExecutor(string id) : Executor<Batch, Converted>(id)
{
    readonly int _number = id[^1] - '1';   // C1 → 0, C2 → 1, C3 → 2

    public override async ValueTask<Converted> HandleAsync(
        Batch batch, IWorkflowContext context, CancellationToken ct = default)
    {
        string[] mine = [.. batch.Files.Where((_, i) => i % 3 == _number)];   // 내 몫만 맡는다
        await Task.Delay(100, ct);                                          // 변환하는 척
        return new Converted(Id, mine);
    }
}

[YieldsOutput(typeof(string))]
internal sealed class MergeExecutor() : Executor<Converted>("Merge")
{
    readonly List<Converted> _results = [];

    // 결과를 하나씩 받아 쌓아 둔다
    public override ValueTask HandleAsync(Converted result, IWorkflowContext context, CancellationToken ct = default)
    {
        _results.Add(result);
        return default;
    }

    // 이번 박자의 배달이 모두 끝나면 한꺼번에 정리한다
    protected override async ValueTask OnMessageDeliveryFinishedAsync(IWorkflowContext context, CancellationToken ct = default)
    {
        if (_results.Count == 0) return;
        await context.YieldOutputAsync(string.Join("\n",
            _results.OrderBy(r => r.Worker).Select(r => $"{r.Worker}: {string.Join(", ", r.Files)}")), ct);
        _results.Clear();
    }
}
