// 예제 16-1 · 읽기 전용 조회 도구
// 책: 16-01. 읽기 전용 조회 도구 설계
// DB 연결은 .NET 공통 부품(DbDataSource)으로 받는다. 어떤 데이터베이스를 쓰든 이 코드는 바뀌지 않는다
using System.ComponentModel;
using System.Data.Common;
using System.Diagnostics;
using Dapper;

namespace BookSamples.Ch16;

public sealed class BizQueryTool(DbDataSource db, ISqlAudit audit)
{
    [Description("재무 업무 DB에서 조회(SELECT)만 실행한다. 결과는 최대 200행.")]
    public async Task<string> RunSelectAsync(
        [Description("실행할 SELECT 문. 테이블 앞에 업무.를 붙인다.")] string sql)
    {
        if (SqlRules.DenyReason(sql) is string reason)          // ① 검사
        {
            await audit.WriteAsync(sql, rows: 0, TimeSpan.Zero, denied: reason);
            return $"실행하지 않았습니다: {reason}";
        }

        string safeSql = SqlRules.LimitRows(SqlRules.Normalize(sql), maxRows: 200);
        var sw = Stopwatch.StartNew();
        await using var conn = await db.OpenConnectionAsync();  // ② 읽기 전용 계정
        var rows = (await conn.QueryAsync(
            new CommandDefinition(safeSql, commandTimeout: 60))).ToList();

        await audit.WriteAsync(safeSql, rows.Count, sw.Elapsed, denied: null);  // ③ 기록
        return ResultTable.ToMarkdown(rows, maxRows: 30);   // 모델에게는 30행까지만
    }
}
