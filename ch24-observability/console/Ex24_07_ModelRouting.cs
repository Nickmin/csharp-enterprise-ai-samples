// 예제 24-7 · 세션마다 경로를 기억하는 라우팅
// 책: 24-04. 비용 관리 — 토큰 사용량과 모델 라우팅
// AI 서버는 필요 없다. 사내·외부 AI 자리에 가짜 모델을 넣어 어느 쪽으로 가는지 본다
#pragma warning disable MAAI001   // 라우팅 클라이언트가 아직 실험 단계
using BookSamples.Ch23;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging.Abstractions;

namespace BookSamples.Ch24;

internal static class Ex24_07
{
    // 화면에서 온 요청 한 건. 사용자가 고른 경로가 들어 있다
    sealed record ScreenRequest(string Question, bool UseDb, string PreferredRoute);

    public static async Task RunAsync()
    {
        IChatClient internalClient = new ScriptedChatClient("(사내 AI가 답함)");
        IChatClient gatedExternalClient = new EgressGateChatClient(
            new ScriptedChatClient("(외부 AI가 답함)"), NullLogger.Instance);

        var router = new RoutePersistingRoutingChatClient(
            new Dictionary<string, IChatClient>
            {
                ["internal"] = internalClient,        // 사내 AI
                ["external"] = gatedExternalClient,   // 23장의 전송 관문을 거친 외부 AI
            },
            new RoutePersistingRoutingChatClientOptions { DefaultRoute = "internal" });

        AIAgent agent = router.AsAIAgent(new ChatClientAgentOptions
        {
            Name = "FinanceRouter",
            ChatOptions = new() { Instructions = "재무 업무 도우미." },
            ChatHistoryProvider = new InMemoryChatHistoryProvider(),
        });

        ScreenRequest dbQuestion = new("부서별 집행액 조회해 줘", UseDb: true, PreferredRoute: "external");
        ScreenRequest ruleQuestion = new("출장 여비 정산 절차 알려줘", UseDb: false, PreferredRoute: "external");
        foreach (ScreenRequest req in new[] { dbQuestion, ruleQuestion })
        {
            Console.WriteLine($"질문: {req.Question} (고른 경로: {req.PreferredRoute})");

            AgentSession session = await agent.CreateSessionAsync();
            // 규칙: DB 조회를 쓰는 대화는 사내 AI로 고정
            router.SetActiveRoute(session, req.UseDb ? "internal" : req.PreferredRoute);
            Console.WriteLine($"이 대화의 경로: {router.GetActiveRoute(session)}");

            Console.WriteLine($"{await agent.RunAsync(req.Question, session)}\n");
        }
    }
}
