// 예제 20-3 · 파일에 검사점을 남기며 실행하기
// 책: 20-02. 검사점과 재개
// AI 서버는 필요 없다. 담당자 차례에서 멈추고, 이어 가기는 예제 20-4가 맡는다
// 책과 다른 점: 검사점을 책의 D 드라이브 대신 실행 폴더의 work/checkpoints에 둔다
using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.AI.Workflows.Checkpointing;
using static BookSamples.Ch20.ReviewWorkflow;

namespace BookSamples.Ch20;

internal static class Ex20_03
{
    internal static readonly string Folder = Path.GetFullPath("work/checkpoints");

    public static async Task RunAsync()
    {
        Workflow workflow = BuildReviewWorkflow();
        var jobs = new JobTable();
        const string jobId = "notice-07";

        using FileSystemJsonCheckpointStore store =
            new(Directory.CreateDirectory(Folder));
        CheckpointManager checkpoints = CheckpointManager.CreateJson(store);

        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(
            workflow, "notice-07.hwpx", checkpoints);

        bool waitingForPerson = false;
        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            if (evt is SuperStepCompletedEvent step
                && step.CompletionInfo?.Checkpoint is CheckpointInfo cp)
            {
                // 작업 표에 '마지막 저장 지점'을 적어 둔다
                await jobs.SaveCheckpointAsync(jobId, cp.SessionId, cp.CheckpointId);
                if (waitingForPerson) break;       // 요청까지 담긴 검사점을 적고 나서 멈춘다
            }
            else if (evt is RequestInfoEvent)
            {
                waitingForPerson = true;           // 사람 차례. 아직 멈추지 않는다
            }
            else if (evt is WorkflowErrorEvent error)
            {
                Console.WriteLine($"[오류] {error.Exception}");
            }
        }
        Console.WriteLine("담당자 확인을 기다리며 멈췄습니다. 프로그램을 꺼도 됩니다. 이어 가려면 20-4를 실행하세요.");
    }
}
