// 예제 19-1 · 세 에이전트를 잇는 보고서 워크플로
// 책: 19-01. 워크플로에 에이전트 넣기
// 필요: Ollama. 자료는 data/집행자료.md(지어낸 숫자)
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch19;

internal static class Ex19_01
{
    public static async Task RunAsync()
    {
        IChatClient chat = LocalAi.CreateChatClient();
        var (drafter, reviewer, polisher) = ReportTeam.Create(chat);

        Workflow workflow = new WorkflowBuilder(drafter)
            .AddEdge(drafter, reviewer)
            .AddEdge(reviewer, polisher)
            .Build();

        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(
            workflow, new ChatMessage(ChatRole.User, File.ReadAllText("data/집행자료.md")));
        await run.TrySendMessageAsync(new TurnToken(emitEvents: true));   // 출발 신호

        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            if (evt is AgentResponseUpdateEvent update)
                Console.Write(update.Update.Text);                // 글자 조각이 흐른다
            else if (evt is WorkflowErrorEvent { Exception: { } error })
                throw error;                                      // 까닭은 실행 메뉴가 알려 준다
        }
        Console.WriteLine();
    }
}

/// <summary>보고서를 함께 쓰는 세 에이전트. 예제 19-2와 19-8에서도 쓴다.</summary>
internal static class ReportTeam
{
    public static (AIAgent Drafter, AIAgent Reviewer, AIAgent Polisher) Create(IChatClient chat)
    {
        AIAgent drafter = chat.AsAIAgent(name: "Drafter",
            instructions: "주어진 자료로 집행 현황 보고서 초안을 쓴다. 숫자는 자료에 있는 것만.");
        AIAgent reviewer = chat.AsAIAgent(name: "Reviewer",
            instructions: "초안의 숫자를 자료와 대조하고, 틀린 곳과 근거 없는 문장을 고친다.");
        AIAgent polisher = chat.AsAIAgent(name: "Polisher",
            instructions: "공문서 문체(개조식, '~함')로 다듬는다. 내용은 바꾸지 않는다.");
        return (drafter, reviewer, polisher);
    }
}
