// 16장의 부품 · 책에는 이름만 나오는 부분을 가장 짧게 채웠다
using System.Text;

namespace BookSamples.Ch16;

public static partial class SqlRules
{
    /// <summary>주석과 문장 끝의 세미콜론을 없앤다. 괄호로 감싸 행 수를 제한하려면 끝에 ;가 남아 있으면 안 된다.</summary>
    public static string Normalize(string sql) => StripComments(sql).Trim().TrimEnd(';').TrimEnd();

    /// <summary>모델이 행 수를 정하지 않았더라도 maxRows행까지만 받는다. LIMIT 대신 쓸 문법은 데이터베이스마다 다르다.</summary>
    public static string LimitRows(string sql, int maxRows) => $"SELECT * FROM (\n{sql}\n) LIMIT {maxRows}";
}

/// <summary>실행한 SQL과 막은 SQL을 남기는 곳. 실제로는 누가 물었는지도 함께 적는다.</summary>
public interface ISqlAudit
{
    Task WriteAsync(string sql, int rows, TimeSpan elapsed, string? denied);
}

public sealed class ConsoleSqlAudit : ISqlAudit
{
    public Task WriteAsync(string sql, int rows, TimeSpan elapsed, string? denied)
    {
        string result = denied is null ? $"{rows}행, {elapsed.TotalMilliseconds:F0}ms" : $"차단 — {denied}";
        Console.WriteLine($"  [감사] {sql.ReplaceLineEndings(" ")} → {result}");
        return Task.CompletedTask;
    }
}

public static class ResultTable
{
    /// <summary>조회한 행들을 마크다운 표로 바꾼다. 모델에게는 앞의 maxRows행만 보여 준다.</summary>
    public static string ToMarkdown(IReadOnlyList<dynamic> rows, int maxRows)
    {
        if (rows.Count == 0) return "조회 결과 0건";

        string[] columns = [.. ((IDictionary<string, object?>)rows[0]).Keys];
        var table = new StringBuilder();
        table.AppendLine($"| {string.Join(" | ", columns)} |");
        table.AppendLine($"|{string.Concat(Enumerable.Repeat("---|", columns.Length))}");
        foreach (IDictionary<string, object?> row in rows.Take(maxRows))
            table.AppendLine($"| {string.Join(" | ", columns.Select(c => Format(row[c])))} |");
        if (rows.Count > maxRows) table.AppendLine($"(전체 {rows.Count}행 가운데 앞의 {maxRows}행)");
        return table.ToString();
    }

    static string Format(object? value) => value switch
    {
        null => "",
        long number => $"{number:N0}",
        double rate => $"{rate:0.0}",
        _ => $"{value}",
    };
}
