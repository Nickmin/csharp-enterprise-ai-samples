// 예제 12-7 · 모델에 넘기기 직전의 내용을 펼쳐 보기
// 책: 12-06. 모델에 보낸 내용 그대로 보기
// 실행은 예제 12-8이 맡는다
using Microsoft.Extensions.AI;

namespace BookSamples.Ch12;

/// <summary>모델에 넘기기 직전의 내용을 화면에 펼친다. 질문이 그대로 보이므로 개발 PC에서만 쓴다.</summary>
public sealed class PromptPeek(IChatClient inner) : DelegatingChatClient(inner)
{
    private int _calls;

    public override Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        CancellationToken ct = default) =>
        base.GetResponseAsync(Show(messages, options), options, ct);

    public override IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        CancellationToken ct = default) =>
        base.GetStreamingResponseAsync(Show(messages, options), options, ct);

    private List<ChatMessage> Show(IEnumerable<ChatMessage> messages, ChatOptions? opt)
    {
        List<ChatMessage> list = [.. messages];
        IEnumerable<string> tools = opt?.Tools?.Select(t => t.Name) ?? [];
        Console.WriteLine($"── 모델 호출 {++_calls} ──");
        Console.WriteLine($"지침 | {opt?.Instructions}");
        Console.WriteLine($"도구 | {string.Join(", ", tools)}");
        foreach (ChatMessage m in list)
            foreach (AIContent c in m.Contents)
                Console.WriteLine($"{m.Role} | {Describe(c)}");
        return list;
    }

    private static string? Describe(AIContent c) => c switch
    {
        TextContent t => t.Text,
        FunctionCallContent f =>
            $"도구 요청 {f.Name}({string.Join(", ", f.Arguments?.Values ?? [])})",
        FunctionResultContent r => $"도구 결과 {r.Result}",
        _ => c.GetType().Name,
    };
}
