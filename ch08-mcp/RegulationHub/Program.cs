using BookSamples;
using BookSamples.Ch08.Hub;

const string Address = "http://localhost:5081";

return await ExampleMenu.RunAsync(args, "8장 MCP로 도구 확장하기 — 사내망에 여는 MCP 서버",
    new("8-7", "규정 도구를 HTTP로 여는 MCP 서버(끝내려면 Ctrl+C)", ServeAsync),
    new("8-9", "새 키를 만들고 설정에 적을 지문 보기", ShowNewKeyAsync),
    new("8-10", "키가 다른 세 곳에서 같은 서버 불러 보기", Ex08_10.RunAsync));

static async Task ServeAsync()
{
    await using WebApplication hub = RegulationHub.Build(Address);
    Console.WriteLine($"MCP 주소: {Address}/mcp  (등록한 키를 X-Api-Key 머리글로 보내야 열린다)");
    await hub.RunAsync();
}

// 키 원문은 이때 한 번만 보인다. 지문은 appsettings.Local.json의 McpKeys에 적는다(적는 모양은 appsettings.json)
static Task ShowNewKeyAsync()
{
    string key = NewKey.Create();
    Console.WriteLine($"쓰는 곳에 건넬 키: {key}");
    Console.WriteLine($"설정에 적을 지문 : {NewKey.PrintOf(key)}");
    return Task.CompletedTask;
}
