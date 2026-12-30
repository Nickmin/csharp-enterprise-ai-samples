// 예제 20-6 · 문서 변환을 하위 워크플로로 묶기
// 책: 20-03. 하위 워크플로로 업무 나누기
using Microsoft.Agents.AI.Workflows;

namespace BookSamples.Ch20;

internal static class Ex20_06
{
    public static async Task RunAsync()
    {
        var read = new StepExecutor("Read", "읽기");
        var extract = new StepExecutor("Extract", "추출");
        var check = new StepExecutor("Check", "점검");
        var receive = new StepExecutor("Receive", "접수");
        var saveExcel = new StepExecutor("SaveExcel", "엑셀 저장");

        // 작은 워크플로: 읽기 → 추출 → 점검
        Workflow convert = new WorkflowBuilder(read)
            .AddEdge(read, extract)
            .AddEdge(extract, check)
            .WithOutputFrom(check)
            .Build();

        // 실행기 하나처럼 감싼다
        ExecutorBinding convertStep = convert.BindAsExecutor("DocConvert");

        // 큰 워크플로: 접수 → [문서 변환] → 엑셀 저장
        Workflow notice = new WorkflowBuilder(receive)
            .AddEdge(receive, convertStep)
            .AddEdge(convertStep, saveExcel)
            .WithOutputFrom(saveExcel)
            .Build();

        await using Run run = await InProcessExecution.RunAsync(notice, "notice-07");
        foreach (WorkflowEvent evt in run.NewEvents)
        {
            if (evt is WorkflowOutputEvent output) Console.WriteLine($"완료: {output.Data}");
            else if (evt is WorkflowErrorEvent error) Console.WriteLine($"[오류] {error.Exception}");
        }
    }
}

// 거쳐 간 단계의 이름을 덧붙이기만 하는 실행기
internal sealed class StepExecutor(string id, string label) : Executor<string, string>(id)
{
    public override ValueTask<string> HandleAsync(string message, IWorkflowContext context, CancellationToken ct = default)
        => ValueTask.FromResult($"{message} → {label}");
}
