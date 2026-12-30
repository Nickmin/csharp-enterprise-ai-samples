// 예제 24-5 · 호출마다 토큰 사용량 남기기
// 책: 24-04. 비용 관리 — 토큰 사용량과 모델 라우팅
// 필요: Ollama
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace BookSamples.Ch24;

internal static class Ex24_05
{
    public static async Task RunAsync()
    {
        const string userId = "user-001";
        var usageStore = new UsageStore();
        AIAgent agent = LocalAi.CreateFinanceHelper();
        AgentSession session = await agent.CreateSessionAsync();

        // using으로 닫아야 쌓인 로그가 화면에 모두 나온다
        using (ILoggerFactory logs = LoggerFactory.Create(b => b.AddSimpleConsole(o => o.SingleLine = true)))
        {
            ILogger logger = logs.CreateLogger("Usage");
            foreach (string question in new[] { "예산 이월이 뭐예요?", "그럼 전용은요?" })
            {
                AgentResponse res = await agent.RunAsync(question, session);

                UsageDetails? u = res.Usage;
                logger.LogInformation("토큰 입력 {In} · 출력 {Out} · 합계 {Total}",
                    u?.InputTokenCount, u?.OutputTokenCount, u?.TotalTokenCount);

                await usageStore.AddAsync(new UsageRow(
                    DateTime.Now, userId, route: "internal",
                    input: u?.InputTokenCount ?? 0, output: u?.OutputTokenCount ?? 0));
            }
        }
        // 둘째 질문은 첫 대화까지 함께 보내므로 입력 토큰이 늘어난다
        Console.WriteLine(usageStore.Summary);
    }
}

// ── 책에는 이름만 나오는 부분 ──

/// <summary>사용량 표의 한 줄. 누가, 어느 경로로, 얼마나 썼는지 남긴다. 질문 내용은 적지 않는다.</summary>
public sealed class UsageRow(DateTime at, string userId, string route, long input, long output)
{
    public DateTime At { get; } = at;
    public string UserId { get; } = userId;
    public string Route { get; } = route;
    public long Input { get; } = input;
    public long Output { get; } = output;
}

/// <summary>사용량을 쌓아 두는 곳. 실제로는 DB 표에 넣는다.</summary>
internal sealed class UsageStore
{
    readonly List<UsageRow> _rows = [];

    public Task AddAsync(UsageRow row)
    {
        _rows.Add(row);
        return Task.CompletedTask;
    }

    public string Summary => string.Join("\n", _rows.GroupBy(r => (r.UserId, r.Route))
        .Select(g => $"{g.Key.UserId} · {g.Key.Route} · {g.Count()}회 · 입력 {g.Sum(r => r.Input):N0} · 출력 {g.Sum(r => r.Output):N0}"));
}
