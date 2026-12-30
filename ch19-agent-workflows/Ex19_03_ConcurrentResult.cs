// 예제 19-3 · 동시 오케스트레이션 결과 받기
// 책: 19-02. 순차·동시 오케스트레이션
// 필요: Ollama
//
// 실행 결과(예제 19-4, 답은 모델에 따라 다릅니다)
//   [Budget] 해당 사업의 남은 예산 범위 안입니다. 다만 집행률이 연간 계획보다 빠릅니다.
//   [Rule] 같은 날 같은 거래처로 두 건이 나뉘어 있어 분할 집행으로 보일 수 있습니다.
//   [Audit] 분할 집행은 감사에서 자주 지적되는 유형입니다. 사유를 적어 두는 것이 좋습니다.
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch19;

internal static class Ex19_03
{
    public static async Task RunAsync()
    {
        Workflow concurrent = Ex19_02.BuildConcurrent(LocalAi.CreateChatClient());

        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(
            concurrent, new ChatMessage(ChatRole.User,
                "이 지출결의에 문제가 있을까요? 같은 날 같은 거래처에 사무용품비로 90만 원과 95만 원을 나누어 결제했습니다."));
        await run.TrySendMessageAsync(new TurnToken(emitEvents: false));

        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            if (evt is WorkflowOutputEvent output
                && output.Data is List<ChatMessage> answers)
            {
                foreach (ChatMessage m in answers)
                    Console.WriteLine($"[{m.AuthorName}] {m.Text}\n");
            }
            else if (evt is WorkflowErrorEvent { Exception: { } error })
            {
                throw error;
            }
        }
    }
}
