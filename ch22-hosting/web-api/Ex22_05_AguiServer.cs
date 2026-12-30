// 예제 22-5 · AG-UI 엔드포인트 열기
// 책: 22-04. 웹 채팅 화면 연결 — AG-UI
// 필요: Ollama. 띄운 뒤 다른 창에서 예제 22-6을 실행한다
// 책과 다른 점: 책에서 생략한 인증 자리에 '내 PC에서 온 요청만 허용'하는 실습용 규칙을 넣었다.
//              운영에서는 23장처럼 사용자 인증을 붙인다
using System.Net;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch22;

internal static class Ex22_05
{
    public static async Task RunAsync()
    {
        IChatClient chatClient = LocalAi.CreateChatClient();

        var builder = WebApplication.CreateBuilder();
        builder.Services.AddAGUIServer();
        builder.Services.AddAuthentication();
        builder.Services.AddAuthorization(rules => rules.DefaultPolicy =
            new AuthorizationPolicyBuilder().RequireAssertion(FromThisPc).Build());
        var app = builder.Build();

        AIAgent agent = chatClient.AsAIAgent(name: "FinanceHelper",
            instructions: "재무 절차와 규정을 쉽게 설명한다.");

        app.MapAGUIServer("/ag-ui", agent).RequireAuthorization();   // 보호는 필수
        await app.RunAsync();
    }

    static bool FromThisPc(AuthorizationHandlerContext check) =>
        (check.Resource as HttpContext)?.Connection.RemoteIpAddress is { } caller && IPAddress.IsLoopback(caller);
}
