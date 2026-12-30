using System.ComponentModel;

namespace BookSamples;

/// <summary>
/// 업무 DB가 없어도 예제를 돌려 볼 수 있게 만든 가상의 조회 도구.
/// 어떤 SELECT를 주어도 아래 표 하나를 돌려준다. 표 이름·부서·금액은 모두 지어낸 것이다.
/// 실제로 DB에 붙는 조회 도구는 16장의 BizQueryTool이다.
/// </summary>
public sealed class SampleBizTool
{
    public const string ExecutionTable = """
        | 부서명 | 예산액(원) | 집행액(원) | 집행률(%) |
        |---|---:|---:|---:|
        | 홍보부서 | 90,000,000 | 37,800,000 | 42.0 |
        | 교육부서 | 150,000,000 | 123,000,000 | 82.0 |
        | 연구부서 | 300,000,000 | 312,000,000 | 104.0 |
        """;

    [Description("재무 업무 DB를 조회(SELECT)만 한다. "
        + "부서별 집행 현황은 업무.부서별집행 표에 있고, 열은 부서명·예산액·집행액·집행률이다.")]
    public Task<string> RunSelectAsync([Description("실행할 SELECT 문 하나")] string sql)
    {
        string oneLine = string.Join(' ', sql.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        Console.WriteLine($"  [가상 DB] {oneLine}");
        return Task.FromResult(ExecutionTable);
    }
}
