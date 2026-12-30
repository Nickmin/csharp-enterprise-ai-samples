// 예제 2-2 · 두 단계짜리 워크플로 맛보기
// 책: 02-03. 에이전트와 워크플로 선택 기준
// AI 서버는 필요 없다
//
// 실행 결과(예제 2-3)
//   NormalizeTitle: (긴급)물품 구매 입찰 공고
//   TitleCheck: 통과 — (긴급)물품 구매 입찰 공고
using Microsoft.Agents.AI.Workflows;

namespace BookSamples.Ch02;

internal static class Ex02_02
{
    public static async Task RunAsync()
    {
        // 1단계: 람다 함수를 실행기로 바꾼다
        Func<string, string> normalize = s => s.Trim().Replace("（", "(").Replace("）", ")");
        var normalizer = normalize.BindAsExecutor("NormalizeTitle");

        // 2단계: 클래스로 만든 실행기
        var checker = new TitleCheckExecutor();

        // 실행기를 에지로 잇고, 마지막 실행기의 결과를 워크플로의 출력으로 삼는다
        var builder = new WorkflowBuilder(normalizer);
        builder.AddEdge(normalizer, checker).WithOutputFrom(checker);
        var workflow = builder.Build();

        await using Run run =
            await InProcessExecution.RunAsync(workflow, "  （긴급）물품 구매 입찰 공고 ");
        foreach (WorkflowEvent evt in run.NewEvents)
        {
            if (evt is ExecutorCompletedEvent done)
                Console.WriteLine($"{done.ExecutorId}: {done.Data}");
        }
    }
}

internal sealed class TitleCheckExecutor() : Executor<string, string>("TitleCheck")
{
    public override ValueTask<string> HandleAsync(
        string title, IWorkflowContext context, CancellationToken ct = default)
        => ValueTask.FromResult(
            title.Contains("공고") ? $"통과 — {title}" : $"확인 필요 — {title}");
}
