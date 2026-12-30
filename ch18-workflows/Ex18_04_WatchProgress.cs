// 예제 18-4 · 이벤트를 받아 진행 상황 보여 주기
// 책: 18-03. 이벤트와 스트리밍
// AI 서버는 필요 없다. 시간을 알리는 이벤트(예제 18-5)도 함께 받는다
//
// 실행 결과(예제 18-6)
//   [시간] 문서 읽기 — 0.4초
//   ○ 문서 읽기 완료
//   ○ 항목 추출 완료
//   ■ 결과: notice-01.txt: 누락 — 추정가격
//   ○ 점검 완료
using Microsoft.Agents.AI.Workflows;

namespace BookSamples.Ch18;

internal static class Ex18_04
{
    public static async Task RunAsync()
    {
        TimedReadExecutor read = new();
        ExtractExecutor extract = new();
        CheckExecutor check = new();
        Workflow workflow = new WorkflowBuilder(read)
            .AddEdge(read, extract)
            .AddEdge(extract, check)
            .WithOutputFrom(check)
            .Build();

        await using StreamingRun run =
            await InProcessExecution.RunStreamingAsync(workflow, "data/notice-01.txt");

        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            switch (evt)
            {
                case ExecutorCompletedEvent done:
                    Console.WriteLine($"○ {Label(done.ExecutorId)} 완료");
                    break;
                case StepTimeEvent time:
                    Console.WriteLine($"[시간] {time.Data}");
                    break;
                case WorkflowOutputEvent output:
                    Console.WriteLine($"■ 결과: {output.Data}");
                    break;
                case ExecutorFailedEvent failed:
                    Console.WriteLine($"× {Label(failed.ExecutorId)} 실패: {failed.Data}");
                    break;
                case WorkflowErrorEvent error:
                    Console.WriteLine($"× 워크플로 오류: {error.Exception?.Message}");
                    break;
            }
        }
    }

    static string Label(string id) => id switch
    {
        "Read" => "문서 읽기", "Extract" => "항목 추출", "Check" => "점검", _ => id
    };
}
