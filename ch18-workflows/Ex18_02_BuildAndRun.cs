// 예제 18-2 · 워크플로 조립하고 한 번에 실행하기
// 책: 18-02. 워크플로 만들고 실행하기
//
// 실행 결과(예제 18-3)
//   [완료] Read
//   [완료] Extract
//   [출력] notice-01.txt: 누락 — 추정가격
//   [완료] Check
using Microsoft.Agents.AI.Workflows;

namespace BookSamples.Ch18;

internal static class Ex18_02
{
    public static async Task RunAsync()
    {
        ReadExecutor read = new();
        ExtractExecutor extract = new();
        CheckExecutor check = new();

        Workflow workflow = new WorkflowBuilder(read)   // ① 시작 실행기
            .AddEdge(read, extract)                      // ② 길 잇기
            .AddEdge(extract, check)
            .WithOutputFrom(check)                       // ③ 출력은 점검 실행기에서
            .Build();                                    // ④ 완성

        // ⑤ 실행: 입력은 시작 실행기가 받는 형식(string)이어야 한다
        await using Run run = await InProcessExecution.RunAsync(workflow, "data/notice-01.txt");
        foreach (WorkflowEvent evt in run.NewEvents)
        {
            if (evt is WorkflowOutputEvent output)
                Console.WriteLine($"[출력] {output.Data}");
            else if (evt is ExecutorCompletedEvent done)
                Console.WriteLine($"[완료] {done.ExecutorId}");
            else if (evt is WorkflowErrorEvent error)
                Console.WriteLine($"[오류] {error.Exception}");
        }
    }
}
