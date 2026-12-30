// 예제 16-2 · 실행 전에 SQL 검사하기
// 책: 16-02. 입력 검증과 최소 권한
using System.Text.RegularExpressions;

namespace BookSamples.Ch16;

public static partial class SqlRules
{
    static readonly Regex Write = new(
        @"\b(INSERT|UPDATE|DELETE|MERGE|DROP|ALTER|CREATE|TRUNCATE|GRANT|REVOKE|EXEC)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    // 개인정보 열(가상 예시). 실제 열 이름 목록은 정보보안 담당과 정한다
    static readonly string[] PersonalColumns =
        ["RRN", "ACCOUNT_NO", "CARD_NO", "MOBILE_NO"];

    public static string? DenyReason(string sql)
    {
        string s = StripComments(sql).Trim();
        if (!(s.StartsWith("SELECT", StringComparison.OrdinalIgnoreCase) ||
              s.StartsWith("WITH", StringComparison.OrdinalIgnoreCase)))
            return "조회(SELECT)만 허용합니다.";
        if (Write.IsMatch(s)) return "쓰기·변경 명령이 들어 있습니다.";
        if (s.TrimEnd(';').Contains(';')) return "여러 문장을 한꺼번에 실행할 수 없습니다.";
        foreach (string col in PersonalColumns)
            if (Regex.IsMatch(s, $@"\b{col}\b", RegexOptions.IgnoreCase))
                return $"개인정보 열({col})은 조회할 수 없습니다.";
        return null;   // 통과
    }

    static string StripComments(string sql)
    {
        string noLine = Regex.Replace(sql, @"--[^\n]*", "");
        return Regex.Replace(noLine, @"/\*.*?\*/", "", RegexOptions.Singleline);
    }
}
