// 예제 23-4 · 외부 AI 앞에 세운 전송 관문
// 책: 23-04. 민감 정보 보호와 Microsoft Purview
// AI 서버는 필요 없다. 가짜 외부 AI에 실제로 무엇이 도착하는지 본다. 예제 24-7도 이 관문을 쓴다
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace BookSamples.Ch23;

public sealed class EgressGateChatClient(IChatClient inner, ILogger log)
    : DelegatingChatClient(inner)
{
    // 한 번에 받을 때도, 흘려 받을 때도(스트리밍) 같은 관문을 지난다
    public override Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        CancellationToken ct = default)
        => base.GetResponseAsync(Filter(messages), options, ct);

    public override IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        CancellationToken ct = default)
        => base.GetStreamingResponseAsync(Filter(messages), options, ct);

    List<ChatMessage> Filter(IEnumerable<ChatMessage> messages)
    {
        var all = messages.ToList();
        var allowed = all.Where(IsAllowedOutside).ToList();     // 허용 목록 방식
        log.LogInformation("[DB 보호] 외부 AI 전송 {Sent}/{Total}건",
                           allowed.Count, all.Count);
        return allowed;
    }

    // 표시가 없는(출처를 모르는) 메시지는 내보내지 않는다
    static bool IsAllowedOutside(ChatMessage m) =>
        m.AdditionalProperties?.TryGetValue("origin", out var o) == true
        && o is "user-text" or "regulation";
}

internal static class Ex23_04
{
    public static async Task RunAsync()
    {
        ChatMessage[] conversation =
        [
            From("user-text", "출장 여비 정산 절차 알려줘."),
            From("regulation", "여비 규정(예시) 제15조(정산) …"),
            From("query-result", "홍보부서 집행액 37,800,000원"),        // 허용 목록에 없다
            new(ChatRole.User, "어디서 왔는지 표시가 없는 글"),           // 모르는 것도 내보내지 않는다
        ];

        var gatewayClient = new ScriptedChatClient("(외부 AI의 답)");
        // using으로 닫아야 쌓인 로그가 화면에 모두 나온다
        using (ILoggerFactory logs = LoggerFactory.Create(b => b.AddSimpleConsole(o => o.SingleLine = true)))
        {
            ILogger logger = logs.CreateLogger("EgressGate");

            // 외부 AI 클라이언트를 만들 때 관문을 끼운다
            IChatClient external = new EgressGateChatClient(gatewayClient, logger);
            await external.GetResponseAsync(conversation);
        }

        Console.WriteLine($"외부 AI에 도착한 글 {gatewayClient.LastMessages.Count}건:");
        foreach (ChatMessage arrived in gatewayClient.LastMessages) Console.WriteLine($"  - {arrived.Text}");
    }

    static ChatMessage From(string origin, string text) =>
        new(ChatRole.User, text) { AdditionalProperties = new() { ["origin"] = origin } };
}
