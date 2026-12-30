// 예제 14-2 · 규정 검색을 붙인 에이전트
// 책: 14-02. 컨텍스트 공급자로 검색 결과 주입하기
// 필요: Ollama
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch14;

internal static class Ex14_02
{
    static readonly RegulationIndex regulationIndex = new();

    // 우리 검색 엔진을 TextSearchProvider가 이해하는 모양으로 바꿔 주는 어댑터
    internal static async Task<IEnumerable<TextSearchProvider.TextSearchResult>> SearchRegulationsAsync(
        string text, CancellationToken ct)
    {
        var hits = await regulationIndex.SearchAsync(text, top: 6, minScore: 0.15, ct);
        Console.WriteLine($"  [검색] {text.ReplaceLineEndings(" ")} → {hits.Count}건");
        return hits.Select(h => new TextSearchProvider.TextSearchResult
        {
            SourceName = $"{h.DocumentTitle} {h.Article}",   // 예: 여비 규정 제12조
            SourceLink = h.DocumentId,                        // 사내 문서 번호
            Text = h.Text
        });
    }

    public static async Task RunAsync()
    {
        IChatClient chatClient = LocalAi.CreateChatClient();

        var searchOptions = new TextSearchProviderOptions
        {
            SearchTime = TextSearchProviderOptions.TextSearchBehavior.BeforeAIInvoke,
            RecentMessageMemoryLimit = 3    // 최근 대화 3개도 검색어에 섞는다
        };

        AIAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
        {
            Name = "RegulationAgent",
            ChatOptions = new()
            {
                Instructions = "제공된 규정 근거 안에서만 답하고 끝에 출처를 밝혀라. " +
                               "근거가 없으면 '규정 자료를 찾지 못했습니다'라고 답하라."
            },
            AIContextProviders = [new TextSearchProvider(SearchRegulationsAsync, searchOptions)],
            ChatHistoryProvider = new InMemoryChatHistoryProvider(new()
            {
                // 검색으로 붙인 근거는 대화 기록에 저장하지 않는다
                StorageInputRequestMessageFilter = msgs => msgs.Where(m => IsUserTurn(m))
            })
        });

        AgentSession session = await agent.CreateSessionAsync();
        Console.WriteLine(await agent.RunAsync("숙박비는 어떻게 지급하나요?", session));
        Console.WriteLine(await agent.RunAsync("그럼 정산은 언제까지 하나요?", session));

        if (session.TryGetInMemoryChatHistory(out var history))
            Console.WriteLine($"기록에 남은 메시지: {history.Count}개(근거 조각은 빠져 있다)");
    }

    // 공급자가 붙인 근거나 다시 읽어 온 기록이 아닌, 이번에 새로 오간 메시지인지 가린다
    static bool IsUserTurn(ChatMessage m)
    {
        var source = m.GetAgentRequestMessageSourceType();
        return source != AgentRequestMessageSourceType.AIContextProvider
            && source != AgentRequestMessageSourceType.ChatHistory;
    }
}
