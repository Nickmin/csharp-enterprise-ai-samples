// 예제 12-2 · 세 가지 미들웨어의 생김새
// 책: 12-02. 미들웨어의 세 가지 유형
// 실행은 예제 12-1이 맡는다
using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch12;

internal static class Middlewares
{
    // ① 채팅 클라이언트 미들웨어: 모델 호출 시간을 잰다
    public static async Task<ChatResponse> TimeModelCall(IEnumerable<ChatMessage> messages,
        ChatOptions? options, IChatClient inner, CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        ChatResponse r = await inner.GetResponseAsync(messages, options, ct);
        Console.WriteLine(
            $"[모델] {sw.Elapsed.TotalSeconds:F1}초, 출력 {r.Usage?.OutputTokenCount} 토큰");
        return r;
    }

    // ② 함수 호출 미들웨어: 어떤 도구가 어떤 인자로 불렸는지 남긴다
    public static async ValueTask<object?> AuditFunctionCall(AIAgent agent, FunctionInvocationContext ctx,
        Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next,
        CancellationToken ct)
    {
        Console.WriteLine($"[도구] {ctx.Function.Name}({string.Join(", ", ctx.Arguments)})");
        return await next(ctx, ct);
    }

    // ③ 에이전트 실행 미들웨어: 주민등록번호 모양의 글자를 가린다
    public static async Task<AgentResponse> MaskPersonalInfo(IEnumerable<ChatMessage> messages,
        AgentSession? session, AgentRunOptions? options, AIAgent inner, CancellationToken ct)
    {
        var rrn = new Regex(@"\d{6}-\d{7}");
        var cleaned = messages.Select(
            m => new ChatMessage(m.Role, rrn.Replace(m.Text, "******-*******")));
        return await inner.RunAsync(cleaned, session, options, ct);
    }
}
