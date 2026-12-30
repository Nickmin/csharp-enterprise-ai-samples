// 예제 10-2 · 메모리 안 기록 + 최근 20개만 유지
// 책: 10-02. 대화 기록 저장 방식
// 필요: Ollama
#pragma warning disable MEAI001   // 기록 줄이기는 실험 단계
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch10;

internal static class Ex10_02
{
    public static async Task RunAsync()
    {
        IChatClient chatClient = LocalAi.CreateChatClient();

        AIAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
        {
            Name = "FinanceHelper",
            ChatOptions = new() { Instructions = "너는 재무 도우미야." },
            ChatHistoryProvider = new InMemoryChatHistoryProvider(
                new() { ChatReducer = new MessageCountingChatReducer(20) })   // 최근 20개만
        });

        AgentSession session = await agent.CreateSessionAsync();
        await agent.RunAsync("예산 전용이 뭐예요?", session);
        await agent.RunAsync("전용하려면 누구 결재가 필요해요?", session);

        if (session.TryGetInMemoryChatHistory(out var history))
            Console.WriteLine($"지금 세션에 쌓인 메시지: {history.Count}개");
    }
}
