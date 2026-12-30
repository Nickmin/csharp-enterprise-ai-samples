// 예제 22-2 · 답변을 글자 조각으로 흘려보내기
// 책: 22-02. ASP.NET Core로 에이전트 API 만들기
// 예제 22-1과 함께 뜬다. 불러 보기:
//   curl.exe -N http://localhost:5000/api/chat/stream -H "Content-Type: application/json" -d "{\"message\":\"hello\"}"
using Microsoft.Agents.AI;

namespace BookSamples.Ch22;

internal static class StreamEndpoint
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/api/chat/stream", (ChatRequest req, AIAgent agent, CancellationToken ct) =>
        {
            async IAsyncEnumerable<string> Pieces()
            {
                await foreach (AgentResponseUpdate u in
                    agent.RunStreamingAsync(req.Message, cancellationToken: ct))
                {
                    if (!string.IsNullOrEmpty(u.Text)) yield return u.Text;
                }
            }
            return TypedResults.ServerSentEvents(Pieces(), eventType: "delta");
        });
    }
}
