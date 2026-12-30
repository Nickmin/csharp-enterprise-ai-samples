// 예제 24-6 · 캐시 토큰을 나눠 비용 계산하기
// 책: 24-04. 비용 관리 — 토큰 사용량과 모델 라우팅
// AI 서버는 필요 없다. 단가와 토큰 수는 계산 방법을 보이려고 지어낸 값이다
using Microsoft.Extensions.AI;

namespace BookSamples.Ch24;

// 토큰 100만 개당 값. 제공처와 계약마다 다르므로 설정에서 읽는다
public sealed record TokenPrice(decimal Input, decimal CachedInput, decimal Output);

public static class TokenCost
{
    public static decimal Of(UsageDetails u, TokenPrice price)
    {
        long input = u.InputTokenCount ?? 0;
        long cached = u.CachedInputTokenCount ?? 0;   // 입력 토큰 안에 이미 들어 있다
        long output = u.OutputTokenCount ?? 0;        // 추론 토큰까지 더한 값이다
        return ((input - cached) * price.Input
                + cached * price.CachedInput
                + output * price.Output) / 1_000_000m;
    }

    public static string Describe(UsageDetails u) =>
        $"입력 {u.InputTokenCount:N0}(캐시 {u.CachedInputTokenCount ?? 0:N0}) · " +
        $"출력 {u.OutputTokenCount:N0}(추론 {u.ReasoningTokenCount ?? 0:N0})";
}

internal static class Ex24_06
{
    public static Task RunAsync()
    {
        var price = new TokenPrice(Input: 2_000m, CachedInput: 200m, Output: 10_000m);   // 원, 예시 단가
        var usage = new UsageDetails
        {
            InputTokenCount = 10_000,
            CachedInputTokenCount = 8_000,
            OutputTokenCount = 2_000,
            ReasoningTokenCount = 1_500,
        };
        // 같은 호출인데 캐시로 읽은 토큰을 모르고 재면 비용이 부풀려진다
        var cacheIgnored = new UsageDetails { InputTokenCount = 10_000, OutputTokenCount = 2_000 };

        Console.WriteLine(TokenCost.Describe(usage));
        Console.WriteLine($"비용: {TokenCost.Of(usage, price):N1}원");
        Console.WriteLine($"캐시를 나누지 않고 재면: {TokenCost.Of(cacheIgnored, price):N1}원");
        return Task.CompletedTask;
    }
}
