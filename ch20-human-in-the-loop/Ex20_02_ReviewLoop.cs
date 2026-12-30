// 예제 20-2 · 요청을 받아 담당자에게 묻고 응답 돌려주기
// 책: 20-01. 휴먼 인 더 루프 — 요청과 응답
using Microsoft.Agents.AI.Workflows;
using static BookSamples.Ch20.Reviewer;
using static BookSamples.Ch20.ReviewWorkflow;

namespace BookSamples.Ch20;

internal static class Ex20_02
{
    public static async Task RunAsync()
    {
        Workflow workflow = BuildReviewWorkflow();

        await using StreamingRun run =
            await InProcessExecution.RunStreamingAsync(workflow, "notice-07.hwpx");

        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            if (evt is RequestInfoEvent info
                && info.Request.TryGetDataAs<ReviewRequest>(out var req))
            {
                ReviewResult result = AskReviewer(req);              // 화면에 보여 주고 받는다
                await run.SendResponseAsync(info.Request.CreateResponse(result));
            }
            else if (evt is WorkflowOutputEvent output)
            {
                Console.WriteLine($"완료: {output.Data}");
            }
            else if (evt is WorkflowErrorEvent error)
            {
                Console.WriteLine($"[오류] {error.Exception}");
            }
        }
    }
}

// 책에는 이름만 나오는 부분: 웹 화면 대신 콘솔에서 담당자에게 묻는다
internal static class Reviewer
{
    public static ReviewResult AskReviewer(ReviewRequest request)
    {
        Console.WriteLine($"[확인 요청] 작업 {request.JobId}");
        foreach (var (key, value) in request.Values) Console.WriteLine($"  {key}: {value}");
        Console.Write("맞으면 y, 아니면 n> ");
        return new ReviewResult(request.JobId, request.Values, Console.ReadLine()?.Trim().ToLowerInvariant() == "y");
    }
}
