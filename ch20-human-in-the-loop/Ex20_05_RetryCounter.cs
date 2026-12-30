// 예제 20-5 · 실행기 필드를 검사점에 담기
// 책: 20-02. 검사점과 재개
// 메모리 검사점으로 되돌아가도 시도 횟수가 이어지는지 본다
using Microsoft.Agents.AI.Workflows;

namespace BookSamples.Ch20;

public sealed record NoticeItems(string FileName, Dictionary<string, string> Values);

internal sealed class AiFillExecutor() : Executor<NoticeItems, NoticeItems>("AiFill")
{
    private int _tries;                       // 필드에 든 값은 저절로 저장되지 않는다
    const string Key = "aifill-tries";

    protected override ValueTask OnCheckpointingAsync(
        IWorkflowContext context, CancellationToken ct = default) =>
        context.QueueStateUpdateAsync(Key, _tries, cancellationToken: ct);

    protected override async ValueTask OnCheckpointRestoredAsync(
        IWorkflowContext context, CancellationToken ct = default) =>
        _tries = await context.ReadStateAsync<int>(Key, cancellationToken: ct);

    public override async ValueTask<NoticeItems> HandleAsync(
        NoticeItems items, IWorkflowContext context, CancellationToken ct = default)
    {
        _tries++;
        Console.WriteLine($"  AI 보완 {_tries}번째");
        return await FillBlanksAsync(items, ct);
    }

    // 책에는 이름만 나오는 부분: AI가 빈칸을 채운 셈 친다
    static Task<NoticeItems> FillBlanksAsync(NoticeItems items, CancellationToken ct)
    {
        items.Values.TryAdd("추정가격", "12,000,000원(예시)");
        return Task.FromResult(items);
    }
}

internal sealed class ReportExecutor() : Executor<NoticeItems, string>("Report")
{
    public override ValueTask<string> HandleAsync(NoticeItems items, IWorkflowContext context, CancellationToken ct = default)
        => ValueTask.FromResult($"{items.FileName}: 항목 {items.Values.Count}개");
}

internal static class Ex20_05
{
    static Workflow Build()
    {
        var fill = new AiFillExecutor();
        var report = new ReportExecutor();
        return new WorkflowBuilder(fill).AddEdge(fill, report).WithOutputFrom(report).Build();
    }

    public static async Task RunAsync()
    {
        CheckpointManager checkpoints = CheckpointManager.CreateInMemory();
        CheckpointInfo? afterFill = null;

        await using (StreamingRun run = await InProcessExecution.RunStreamingAsync(
            Build(), new NoticeItems("notice-07", []), checkpoints))
        {
            await foreach (WorkflowEvent evt in run.WatchStreamAsync())
            {
                if (evt is SuperStepCompletedEvent step) afterFill ??= step.CompletionInfo?.Checkpoint;
                else if (evt is WorkflowOutputEvent output) Console.WriteLine($"첫 실행 완료: {output.Data}");
            }
        }

        // 새 워크플로(필드는 0)로 되살려 다시 입력을 주면, 횟수가 1이 아니라 2부터 이어진다
        await using StreamingRun resumed =
            await InProcessExecution.ResumeStreamingAsync(Build(), afterFill!, checkpoints);
        await resumed.TrySendMessageAsync(new NoticeItems("notice-08", []));
        await foreach (WorkflowEvent evt in resumed.WatchStreamAsync())
            if (evt is WorkflowOutputEvent output) Console.WriteLine($"이어 간 뒤 완료: {output.Data}");
    }
}
