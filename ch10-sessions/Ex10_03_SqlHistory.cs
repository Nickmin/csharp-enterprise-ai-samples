// 예제 10-3을 돌려 보는 코드(공급자는 SqlChatHistoryProvider.cs)
// 책: 10-03. 대화 기록을 DB에 저장하기
// 필요: Ollama, SQL Server. 연결 문자열은 AGENT_DB에서만 읽고 소스에는 적지 않는다
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch10;

internal static class Ex10_03
{
    public static async Task RunAsync()
    {
        var history = new SqlChatHistoryProvider(SampleEnv.Require("AGENT_DB"));
        AIAgent agent = LocalAi.CreateChatClient().AsAIAgent(new ChatClientAgentOptions
        {
            Name = "FinanceHelper",
            ChatOptions = new() { Instructions = "너는 재무 도우미야. 한 문장으로 답해." },
            ChatHistoryProvider = history
        });

        AgentSession session = await agent.CreateSessionAsync();
        foreach (string say in new[] { "저는 홍보부서에서 일해요. 기억해 주세요.", "제가 어느 부서라고 했죠?" })
        {
            Console.WriteLine($"질문> {say}");
            Console.WriteLine(await agent.RunAsync(say, session));
        }

        // 대화는 DB에 있고, 세션에는 그 대화를 찾아갈 열쇠만 들어 있다
        Console.WriteLine($"세션에 담긴 것: {(await agent.SerializeSessionAsync(session)).GetRawText()}");
    }
}
