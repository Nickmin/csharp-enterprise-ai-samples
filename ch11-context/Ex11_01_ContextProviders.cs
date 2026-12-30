// 예제 11-1 · 컨텍스트 공급자 여러 개 달기
// 책: 11-01. 컨텍스트 공급자 이해하기
// 필요: Ollama(대화 모델과 임베딩 모델)
// 책과 다른 점: AGENT_DB 값이 없으면 지난 대화를 SQL Server 대신 메모리에 둔다
using BookSamples.Ch10;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch11;

internal static class Ex11_01
{
    public static async Task RunAsync()
    {
        IChatClient chatClient = LocalAi.CreateChatClient();

        // 책에는 이름만 나오는 두 공급자
        var regulationSearchProvider = new TextSearchProvider(FindRegulationsAsync);
        var memoryProvider = Ex11_03.CreateMemoryProvider(userId: "user-001");

        AIAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
        {
            Name = "FinanceHelper",
            ChatOptions = new() { Instructions = "너는 재무 도우미야." },
            // 지난 대화: 하나
            ChatHistoryProvider = SampleEnv.Get("AGENT_DB") is { } connectionString
                ? new SqlChatHistoryProvider(connectionString)
                : new InMemoryChatHistoryProvider(),
            // 추가 맥락: 여러 개
            AIContextProviders =
            [
                new FiscalCalendarProvider(),      // 11-02절: 오늘 날짜와 회계연도
                regulationSearchProvider,          // 14장: 규정 검색(RAG)
                memoryProvider                     // 11-03절: 장기 메모리
            ]
        });

        AgentSession session = await agent.CreateSessionAsync();
        session.StateBag.SetValue("Department", "홍보부서");
        Console.WriteLine(await agent.RunAsync("올해는 몇 년 회계이고, 숙박비는 어떻게 지급하나요?", session));
    }

    // 검색 공급자는 '질문을 받아 조각들을 돌려주는 함수'만 있으면 된다
    static async Task<IEnumerable<TextSearchProvider.TextSearchResult>> FindRegulationsAsync(
        string question, CancellationToken ct)
    {
        var hits = await new RegulationIndex().SearchAsync(question, top: 3, minScore: 0.15, ct);
        return hits.Select(hit => new TextSearchProvider.TextSearchResult
        {
            SourceName = hit.Source,
            Text = hit.Text
        });
    }
}
