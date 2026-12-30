// 예제 8-10 · 실행 결과 — 키가 다른 세 곳에서 같은 서버 불러 보기
// 책: 08-06. 사내망에 여는 MCP 서버
// AI 서버는 필요 없다. 서버와 부르는 쪽을 이 프로그램 하나로 함께 띄운다
//
// 실행 결과
//   [규정 안내봇]
//     도구: search_regulation
//     거절: Request failed (remote): Access forbidden: This tool requires authorization.
//   [문서관리 담당]
//     도구: search_regulation, add_regulation
//     올리기: ‘여비 지침’ 문서를 올렸습니다. 올린 곳: 문서관리 담당
//   [키 없음]
//     거절: Response status code does not indicate success: 401 (Unauthorized).
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace BookSamples.Ch08.Hub;

internal static class Ex08_10
{
    public static async Task RunAsync()
    {
        // 키는 실행할 때마다 새로 만들고, 서버에는 지문만 건넨다
        string reader = NewKey.Create(), editor = NewKey.Create();
        await using WebApplication server = RegulationHub.Build("http://127.0.0.1:0",   // 0: 비어 있는 포트
            new McpKey("규정 안내봇", "reader", NewKey.PrintOf(reader)),
            new McpKey("문서관리 담당", "editor", NewKey.PrintOf(editor)));
        await server.StartAsync();
        var address = new Uri(new Uri(server.Urls.First()), "/mcp");

        await VisitAsync(address, "규정 안내봇", reader);
        await VisitAsync(address, "문서관리 담당", editor);
        await VisitAsync(address, "키 없음", key: null);
    }

    static async Task VisitAsync(Uri address, string who, string? key)
    {
        Console.WriteLine($"[{who}]");
        var http = new HttpClient();
        if (key is not null) http.DefaultRequestHeaders.Add("X-Api-Key", key);
        try
        {
            await using McpClient mcp = await McpClient.CreateAsync(new HttpClientTransport(
                new() { Endpoint = address, TransportMode = HttpTransportMode.StreamableHttp }, http));
            Console.WriteLine($"  도구: {string.Join(", ", (await mcp.ListToolsAsync()).Select(t => t.Name))}");

            CallToolResult added = await mcp.CallToolAsync("add_regulation", new Dictionary<string, object?>
            {
                ["title"] = "여비 지침",
                ["text"] = "숙박비는 실제로 쓴 금액으로 정산한다.",
            });
            Console.WriteLine($"  올리기: {string.Concat(added.Content.OfType<TextContentBlock>().Select(t => t.Text))}");
        }
        catch (Exception ex)   // 권한이 모자라면 서버가 돌려보낸 까닭을 그대로 보여 준다
        {
            Console.WriteLine($"  거절: {ex.Message}");
        }
    }
}
