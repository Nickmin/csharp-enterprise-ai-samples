// 예제 22-6 · AG-UI 서버를 에이전트처럼 부르기
// 책: 22-04. 웹 채팅 화면 연결 — AG-UI
// 필요: 먼저 다른 창에서 예제 22-5를 띄워 둔다. 주소는 AGUI_SERVER_URL로 바꿀 수 있다
using AGUI.Client;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch22.Clients;

internal static class Ex22_06
{
    public static async Task RunAsync()
    {
        string address = SampleEnv.Get("AGUI_SERVER_URL") ?? "http://localhost:5000/ag-ui";

        using HttpClient http = new() { Timeout = TimeSpan.FromSeconds(120) };
        AGUIChatClient client = new(new(http, address));
        AIAgent remote = client.AsAIAgent(name: "agui-client");

        AgentSession session = await remote.CreateSessionAsync();
        await foreach (AgentResponseUpdate u in
            remote.RunStreamingAsync("출장 여비 정산 절차는?", session))
            Console.Write(u.Text);
        Console.WriteLine();
    }
}
