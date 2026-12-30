// 예제 19-6 · 작성자와 검토자의 그룹 채팅
// 책: 19-03. 핸드오프·그룹 채팅·Magentic 오케스트레이션
// 필요: Ollama
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch19;

internal static class Ex19_06
{
    const string Facts = "홍보부서의 3분기 예산 집행률은 42.0%이고, 행사 두 건이 4분기로 미뤄졌다.";

    public static async Task RunAsync()
    {
        IChatClient chat = LocalAi.CreateChatClient();
        AIAgent writer = chat.AsAIAgent(name: "Writer",
            instructions: "주어진 사실만으로 보고서 문장을 세 줄 이내로 쓴다. 지적을 받으면 고쳐 쓴다.");
        AIAgent reviewer = chat.AsAIAgent(name: "Reviewer",
            instructions: "바로 앞의 글에서 고칠 점을 한 가지만 짚는다. 고칠 것이 없으면 '이대로 좋습니다'라고 한다.");

        // 둘이 번갈아 말한다. 끝없이 주고받지 않도록 횟수를 정해 둔다
        Workflow meeting = AgentWorkflowBuilder
            .CreateGroupChatBuilderWith(agents =>
                new RoundRobinGroupChatManager(agents) { MaximumIterationCount = 4 })
            .AddParticipants(writer, reviewer)
            .WithName("보고서 검토 회의")
            .WithDescription("작성자가 쓰고 검토자가 지적하는 과정을 최대 4번 반복")
            .Build();

        await WorkflowConsole.StreamAsync(meeting,
            new ChatMessage(ChatRole.User, $"다음 사실을 보고서 문장으로 써 줘: {Facts}"));
    }
}
