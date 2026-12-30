// 예제 23-2 · 윈도 인증과 정책으로 채팅 API 보호하기
// 책: 23-03. 사용자 인증과 도구별 권한
// 필요: 윈도의 IIS 또는 IIS Express(Visual Studio에서 [IIS Express]로 실행), Ollama
//       윈도 인증은 IIS가 맡아 처리하므로 dotnet run으로는 시험할 수 없다
using BookSamples;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;                    // UseClaimsBasedAgentIsolation
using Microsoft.AspNetCore.Server.IISIntegration;

SampleEnv.Load();
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton(LocalAi.CreateFinanceHelper());

builder.Services.AddAuthentication(IISDefaults.AuthenticationScheme);   // IIS 윈도 인증
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("FinChat", p => p.RequireAuthenticatedUser())
    .AddPolicy("FinAdmin", p => p.RequireRole(@"MYORG\AI관리자"));   // 윈도 그룹(예시)
builder.Services.AddHttpContextAccessor();
builder.Services.UseClaimsBasedAgentIsolation();      // 세션·대화를 사용자별로 격리

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/api/chat", ChatHandler).RequireAuthorization("FinChat");
app.MapPost("/api/examples/approve", ApproveHandler).RequireAuthorization("FinAdmin");
app.Run();

// ── 책에는 이름만 나오는 두 처리기 ──
static async Task<IResult> ChatHandler(ChatRequest request, AIAgent agent, CancellationToken ct)
{
    AgentResponse answer = await agent.RunAsync(request.Message, cancellationToken: ct);
    return Results.Ok(new { answer = answer.Text });
}

// 누가 승인했는지는 요청 본문이 아니라 로그인 정보에서 가져온다
static IResult ApproveHandler(ApproveRequest request, HttpContext http) =>
    Results.Ok(new { request.ExampleId, approvedBy = http.User.Identity?.Name });

public sealed record ChatRequest(string Message);
public sealed record ApproveRequest(long ExampleId);
