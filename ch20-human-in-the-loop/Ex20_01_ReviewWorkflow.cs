// 예제 20-1 · 담당자 확인 단계가 있는 워크플로
// 책: 20-01. 휴먼 인 더 루프 — 요청과 응답
// 실행은 예제 20-2가 맡는다. 예제 20-3과 20-4도 같은 워크플로를 쓴다
using Microsoft.Agents.AI.Workflows;

namespace BookSamples.Ch20;

public sealed record ReviewRequest(string JobId, Dictionary<string, string> Values);
public sealed record ReviewResult(string JobId, Dictionary<string, string> Values,
                                  bool Approved);

internal static class ReviewWorkflow
{
    public static Workflow BuildReviewWorkflow()
    {
        // 포트: ReviewRequest를 보내고 ReviewResult를 받는다
        RequestPort review = RequestPort.Create<ReviewRequest, ReviewResult>("ConfirmItems");

        var extract = new ExtractForReviewExecutor();   // 항목 추출 → ReviewRequest
        var export = new ExportExecutor();               // ReviewResult → 엑셀 저장

        Workflow workflow = new WorkflowBuilder(extract)
            .AddEdge(extract, review)      // 추출한 값을 사람에게 보내고
            .AddEdge(review, export)       // 사람이 확인한 값으로 엑셀을 만든다
            .WithOutputFrom(export)
            .Build();
        return workflow;
    }
}

// 책에는 이름만 나오는 두 실행기. 문서를 읽는 대신 정해 둔 값을 돌려준다
internal sealed class ExtractForReviewExecutor() : Executor<string, ReviewRequest>("Extract")
{
    public override ValueTask<ReviewRequest> HandleAsync(
        string fileName, IWorkflowContext context, CancellationToken ct = default)
        => ValueTask.FromResult(new ReviewRequest(Path.GetFileNameWithoutExtension(fileName), new()
        {
            ["공고명"] = "사무용품 구매 입찰 공고(예시)",
            ["입찰마감일시"] = "2026-12-15 10:00",
        }));
}

internal sealed class ExportExecutor() : Executor<ReviewResult, string>("Export")
{
    public override ValueTask<string> HandleAsync(
        ReviewResult result, IWorkflowContext context, CancellationToken ct = default)
        => ValueTask.FromResult(result.Approved
            ? $"{result.JobId}.xlsx 저장 — {string.Join(", ", result.Values.Select(v => $"{v.Key}={v.Value}"))}"
            : $"{result.JobId} 반려 — 저장하지 않음");
}
