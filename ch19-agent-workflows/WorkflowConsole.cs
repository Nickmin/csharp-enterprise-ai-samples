// 19장의 부품 · 에이전트가 든 워크플로를 돌리며 글자 조각을 화면에 찍는다
// 흐름은 예제 19-1과 같고, 누가 쓴 글인지 이름을 함께 보여 준다. 예제 19-2, 19-5, 19-6이 쓴다
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch19;

internal static class WorkflowConsole
{
    public static async Task StreamAsync(Workflow workflow, ChatMessage input)
    {
        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(workflow, input);
        await run.TrySendMessageAsync(new TurnToken(emitEvents: true));   // 출발 신호

        string? current = null;
        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            if (evt is AgentResponseUpdateEvent update)
            {
                string who = update.Update.AuthorName ?? update.ExecutorId;
                if (who != current) Console.Write($"\n\n[{current = who}]\n");
                Console.Write(update.Update.Text);
            }
            else if (evt is WorkflowErrorEvent { Exception: { } error })
            {
                throw error;   // 까닭은 실행 메뉴가 알려 준다
            }
        }
        Console.WriteLine();
    }
}
