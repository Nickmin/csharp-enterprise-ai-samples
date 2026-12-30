// 24장의 부품 · 끝난 구간의 이름을 화면에 찍기
// 대시보드(예제 24-2)가 없어도 어떤 구간이 생기는지 볼 수 있다
using System.Diagnostics;

namespace BookSamples.Ch24;

internal static class Tracing
{
    public static IDisposable PrintSpansOf(string source)
    {
        var printer = new ActivityListener
        {
            ShouldListenTo = candidate => candidate.Name == source,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
            ActivityStopped = span => Console.WriteLine($"  [구간] {span.DisplayName} — {span.Duration.TotalMilliseconds:F0}ms"),
        };
        ActivitySource.AddActivityListener(printer);
        return printer;
    }
}
