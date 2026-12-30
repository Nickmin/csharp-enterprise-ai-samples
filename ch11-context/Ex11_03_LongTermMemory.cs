// 예제 11-3 · 사용자별 장기 메모리 달기
// 책: 11-03. 장기 메모리 — 채팅 기록 메모리 공급자
// 필요: Ollama(대화 모델과 임베딩 모델 bge-m3)
using CommunityToolkit.VectorData.InMemory;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;

namespace BookSamples.Ch11;

internal static class Ex11_03
{
    public static async Task RunAsync()
    {
        IChatClient chatClient = LocalAi.CreateChatClient();
        string userId = "user-001";   // 로그인한 직원 식별자

        AIAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
        {
            ChatOptions = new() { Instructions = "너는 재무 도우미야." },
            AIContextProviders = [CreateMemoryProvider(userId)]
        });

        // 첫째 세션에서 한 말을 둘째 세션에서도 찾아 쓴다
        AgentSession first = await agent.CreateSessionAsync();
        Console.WriteLine(await agent.RunAsync("저는 교육사업 예산을 맡고 있어요.", first));
        AgentSession second = await agent.CreateSessionAsync();
        Console.WriteLine(await agent.RunAsync("제가 맡은 예산이 뭐였죠?", second));
    }

    // 예제 11-1도 같은 공급자를 쓰도록 따로 떼어 두었다
    internal static AIContextProvider CreateMemoryProvider(string userId)
    {
        // 사내 Ollama의 임베딩 모델(bge-m3, 1024차원)로 문장을 벡터로 바꾼다
        var embedder = LocalAi.CreateEmbedder();
        VectorStore memoryStore = new InMemoryVectorStore(
            new InMemoryVectorStoreOptions { EmbeddingGenerator = embedder });

        return new ChatHistoryMemoryProvider(memoryStore, collectionName: "memories",
            vectorDimensions: 1024,
            session => new ChatHistoryMemoryProvider.State(
                storageScope: new() { UserId = userId,
                                      SessionId = Guid.NewGuid().ToString() },
                searchScope: new() { UserId = userId }));   // 찾을 때는 이 사용자의 기억만
    }
}
