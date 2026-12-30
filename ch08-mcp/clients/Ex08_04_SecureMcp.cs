// 예제 8-4 · 보호된 MCP 서버에 연결하기
// 책: 08-04. 보호된 MCP 서버 연결과 인증
// 필요: ① 키로 지키는 서버(INTERNAL_MCP_URL, MCP_API_KEY)  ② 로그인(OAuth)으로 지키는 서버(OAUTH_MCP_URL)
//       둘 가운데 주소를 넣은 쪽만 실행한다. ①은 예제 8-7의 서버를 내 PC에 띄워 시험할 수 있다
using ModelContextProtocol.Client;

namespace BookSamples.Ch08;

internal static class Ex08_04
{
    public static async Task RunAsync()
    {
        if (SampleEnv.Get("INTERNAL_MCP_URL") is string internalUrl)
        {
            // ① 사내망 MCP 서버: 고정 키를 머리글에 붙인다
            string mcpKey = SampleEnv.Require("MCP_API_KEY");
            var http = new HttpClient(new ApiKeyHandler(mcpKey));
            await using var internalMcp = await McpClient.CreateAsync(new HttpClientTransport(new()
            {
                Endpoint = new Uri(internalUrl),
                Name = "InternalMcp",
                TransportMode = HttpTransportMode.StreamableHttp,
            }, http));
            await ShowToolsAsync("키로 지키는 서버", internalMcp);
        }
        else Console.WriteLine("① INTERNAL_MCP_URL 값이 없어 건너뜁니다.");

        if (SampleEnv.Get("OAUTH_MCP_URL") is string oauthUrl)
        {
            // ② OAuth로 보호된 MCP 서버: 로그인해서 토큰을 받는다
            await using var oauthMcp = await McpClient.CreateAsync(new HttpClientTransport(new()
            {
                Endpoint = new Uri(oauthUrl),
                Name = "SecureClient",
                OAuth = new()
                {
                    DynamicClientRegistration = new() { ClientName = "FinAgent" },
                    RedirectUri = new Uri("http://localhost:1179/callback"),
                    // 브라우저를 열고 인가 코드를 받는 함수
                    AuthorizationCallbackHandler = OAuthCallback.HandleAsync,
                }
            }, new HttpClient()));
            await ShowToolsAsync("로그인으로 지키는 서버", oauthMcp);
        }
        else Console.WriteLine("② OAUTH_MCP_URL 값이 없어 건너뜁니다.");
    }

    static async Task ShowToolsAsync(string title, McpClient mcp)
    {
        IList<McpClientTool> tools = await mcp.ListToolsAsync();
        Console.WriteLine($"[{title}] 도구 {tools.Count}개: {string.Join(", ", tools.Select(t => t.Name))}");
    }
}

sealed class ApiKeyHandler(string key) : DelegatingHandler(new HttpClientHandler())
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
                                                           CancellationToken ct)
    {
        request.Headers.Add("X-Api-Key", key);   // 머리글 이름은 서버 규칙에 맞춘다
        return base.SendAsync(request, ct);
    }
}
