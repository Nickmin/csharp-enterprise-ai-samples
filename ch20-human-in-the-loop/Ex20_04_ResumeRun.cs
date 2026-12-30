// 예제 20-4 · 저장 지점에서 이어 가기
// 책: 20-02. 검사점과 재개
// AI 서버는 필요 없다. 예제 20-3을 먼저 실행한다
using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.AI.Workflows.Checkpointing;
using static BookSamples.Ch20.Reviewer;
using static BookSamples.Ch20.ReviewWorkflow;

namespace BookSamples.Ch20;

internal static class Ex20_04
{
    public static async Task RunAsync()
    {
        var jobs = new JobTable();
        const string jobId = "notice-07";
        using FileSystemJsonCheckpointStore store =
            new(Directory.CreateDirectory(Ex20_03.Folder));
        CheckpointManager checkpoints = CheckpointManager.CreateJson(store);

        (string sessionId, string checkpointId) = await jobs.GetCheckpointAsync(jobId);
        var from = new CheckpointInfo(sessionId, checkpointId);

        Workflow workflow = BuildReviewWorkflow();       // 예제 20-1과 똑같이 새로 조립한다
        await using StreamingRun resumed =
            await InProcessExecution.ResumeStreamingAsync(workflow, from, checkpoints);

        await foreach (WorkflowEvent evt in resumed.WatchStreamAsync())
        {
            // 멈췄던 요청이 다시 나오면 사람의 응답을 넣어 준다
            if (evt is RequestInfoEvent info
                && info.Request.TryGetDataAs<ReviewRequest>(out var pending))
            {
                ReviewResult reviewResult = AskReviewer(pending);
                await resumed.SendResponseAsync(info.Request.CreateResponse(reviewResult));
            }
            else if (evt is WorkflowOutputEvent output)
                Console.WriteLine($"완료: {output.Data}");
            else if (evt is WorkflowErrorEvent error)
                Console.WriteLine($"[오류] {error.Exception}");
        }
    }
}
