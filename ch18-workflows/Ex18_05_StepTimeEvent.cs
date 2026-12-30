// 예제 18-5 · 단계별 소요 시간을 알리는 이벤트
// 책: 18-03. 이벤트와 스트리밍
// 실행은 예제 18-4가 맡는다
using System.Diagnostics;
using Microsoft.Agents.AI.Workflows;

namespace BookSamples.Ch18;

public sealed class StepTimeEvent(string step, TimeSpan elapsed)
    : WorkflowEvent($"{step} — {elapsed.TotalSeconds:F1}초");

// 예제 18-1의 ReadExecutor에 시간을 재는 두 줄을 더한 실행기
internal sealed class TimedReadExecutor() : Executor<string, NoticeDoc>("Read")
{
    public override async ValueTask<NoticeDoc> HandleAsync(
        string path, IWorkflowContext context, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        string text = await File.ReadAllTextAsync(path, ct);
        await context.AddEventAsync(new StepTimeEvent("문서 읽기", sw.Elapsed), ct);
        return new NoticeDoc(Path.GetFileName(path), text);
    }
}
