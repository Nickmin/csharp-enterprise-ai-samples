// 예제 22-1 · 에이전트를 등록하고 채팅 API 열기
// 책: 22-02. ASP.NET Core로 에이전트 API 만들기
// 필요: Ollama. 띄운 뒤 다른 창에서 아래처럼 불러 본다(PowerShell)
//   Invoke-RestMethod http://localhost:5000/api/chat -Method Post -ContentType "application/json; charset=utf-8" `
//     -Body '{"message":"출장 여비 정산 절차 알려줘"}'
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace BookSamples.Ch22;

internal static class Ex22_01
{
    public static async Task RunAsync()
    {
        var builder = WebApplication.CreateBuilder();

        // ① 사내 AI 채팅 클라이언트 — 주소는 설정에서, 코드에 쓰지 않는다
        builder.Services.AddSingleton<IChatClient>(_ => new OllamaApiClient(
            new Uri(builder.Configuration["AI:Internal:Endpoint"]!),
            builder.Configuration["AI:Internal:ChatModel"] ?? "qwen2.5:7b"));

        // ② 에이전트 — 앱 전체에서 하나를 함께 쓴다
        builder.Services.AddSingleton<AIAgent>(sp => sp.GetRequiredService<IChatClient>()
            .AsAIAgent(name: "FinanceHelper",
                       instructions: File.ReadAllText("Prompts/finance-helper.md")));

        var app = builder.Build();

        // ③ 채팅 API
        app.MapPost("/api/chat", async (ChatRequest req, AIAgent agent, CancellationToken ct) =>
        {
            AgentResponse res = await agent.RunAsync(req.Message, cancellationToken: ct);
            return Results.Ok(new { answer = res.Text });
        });

        StreamEndpoint.Map(app);   // 흘려보내는 주소도 함께 연다(예제 22-2)
        await app.RunAsync();
    }
}

public sealed record ChatRequest(string Message, string? SessionId);
