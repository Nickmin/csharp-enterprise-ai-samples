using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

namespace BookSamples;

/// <summary>
/// 정해 둔 답을 차례로 돌려주는 가짜 모델. AI 서버가 없어도 흐름을 볼 수 있고,
/// '거부하는 답'처럼 진짜 모델로는 때맞춰 만들기 어려운 상황을 똑같이 되풀이할 수 있다.
/// </summary>
public sealed class ScriptedChatClient(params string[] replies) : IChatClient
{
    int _next;

    /// <summary>답하기 전에 기다릴 시간.</summary>
    public TimeSpan Delay { get; init; }

    /// <summary>마지막으로 받은 메시지들. 모델에 실제로 무엇이 갔는지 확인할 때 쓴다.</summary>
    public IReadOnlyList<ChatMessage> LastMessages { get; private set; } = [];

    public async Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages,
        ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        LastMessages = messages.ToList();
        await Task.Delay(Delay, cancellationToken);
        string text = replies[Math.Min(_next++, replies.Length - 1)];   // 다 쓰면 마지막 답을 되풀이한다
        return new ChatResponse(new ChatMessage(ChatRole.Assistant, text))
        {
            Usage = new UsageDetails { InputTokenCount = 10, OutputTokenCount = text.Length, TotalTokenCount = 10 + text.Length }
        };
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages,
        ChatOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        foreach (ChatResponseUpdate update in (await GetResponseAsync(messages, options, cancellationToken)).ToChatResponseUpdates())
            yield return update;
    }

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose() { }
}
