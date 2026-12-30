// 예제 8-7 · 규정 도구를 HTTP로 여는 MCP 서버
// 책: 08-06. 사내망에 여는 MCP 서버
// AI 서버는 필요 없다. 키 목록은 appsettings.json 모양(예제 8-9)으로 적는다
// 책과 다른 점: 예제 8-10에서도 같은 서버를 띄우도록 서버 만들기를 Build 메서드에 담았다
using System.ComponentModel;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using ModelContextProtocol.Server;

namespace BookSamples.Ch08.Hub;

public static class RegulationHub
{
    public static WebApplication Build(string address, params McpKey[] keys)
    {
        var builder = WebApplication.CreateBuilder();
        Prepare(builder, address, keys);

        // ① 누가 왔는지: 머리글의 키를 보고 이름과 역할을 정한다(예제 8-8)
        builder.Services.AddAuthentication("ApiKey")
            .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthHandler>("ApiKey", null);
        builder.Services.AddAuthorization();

        // ② 도구를 HTTP로 열고, 역할에 맞는 도구만 보여 준다
        builder.Services.AddMcpServer()
            .WithHttpTransport()
            .AddAuthorizationFilters()
            .WithTools<RegulationTools>();

        var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapMcp("/mcp").RequireAuthorization();   // 키가 없으면 문 앞에서 돌려보낸다
        return app;
    }

    // 실습용 준비: 주소와 키 목록을 넣고, 기록은 경고부터만 남긴다
    static void Prepare(WebApplicationBuilder builder, string address, McpKey[] keys)
    {
        builder.WebHost.UseUrls(address);
        builder.Logging.SetMinimumLevel(LogLevel.Warning);
        builder.Logging.AddFilter("ModelContextProtocol", LogLevel.None);   // 거절할 때마다 남는 긴 기록은 끈다. 운영에서는 이 줄을 지운다
        // 내 키 목록은 저장소에 올리지 않는 파일에 따로 둔다. 코드로 건넨 키가 있으면 그것이 우선한다
        builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true);
        builder.Configuration.AddInMemoryCollection(keys.SelectMany(ToSettings));
    }

    static IEnumerable<KeyValuePair<string, string?>> ToSettings(McpKey key, int i) =>
    [
        new($"McpKeys:{i}:Name", key.Name),
        new($"McpKeys:{i}:Role", key.Role),
        new($"McpKeys:{i}:Sha256", key.Sha256),
    ];
}

[McpServerToolType]
public sealed class RegulationTools
{
    [McpServerTool(Name = "search_regulation")]
    [Description("재무 규정에서 질문과 관련된 조항을 찾는다.")]
    public static string Search(string question) => RegulationStore.Find(question);

    [McpServerTool(Name = "add_regulation")]
    [Authorize(Roles = "editor")]            // 문서 담당에게만 보이고, 실행된다
    [Description("새 규정 문서를 검색 대상에 올린다.")]
    public static string Add(ClaimsPrincipal user, string title, string text) =>
        RegulationStore.Add(title, text, addedBy: user.Identity!.Name!);
}
