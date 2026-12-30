// 예제 1-2 · 규칙은 함수로 — 심야 사용 판정
// 책: 01-03. 에이전트가 필요한 일과 함수로 충분한 일
using System.ComponentModel;

namespace BookSamples.Ch01;

public static class CardRules
{
    // 규칙이 분명한 판정은 AI가 아니라 함수가 맡는다
    [Description("법인카드 사용 시각이 심야(23:00~06:00)인지 판정합니다.")]
    public static bool IsLateNight([Description("사용 시각, 예: 23:30")] string time)
    {
        var t = TimeOnly.Parse(time);
        return t >= new TimeOnly(23, 0) || t < new TimeOnly(6, 0);
    }
}

internal static class Ex01_02
{
    public static Task RunAsync()
    {
        foreach (string time in new[] { "22:59", "23:00", "23:30", "05:59", "06:00", "12:00" })
            Console.WriteLine($"{time} → {(CardRules.IsLateNight(time) ? "심야" : "심야 아님")}");
        return Task.CompletedTask;
    }
}
