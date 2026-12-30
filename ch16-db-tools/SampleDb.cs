// 16장의 부품 · 설치할 것 없이 쓰는 가상 업무 DB
using System.Data;
using System.Data.Common;
using Dapper;
using Microsoft.Data.Sqlite;

namespace BookSamples.Ch16;

/// <summary>
/// 실행할 때마다 data/sample-biz.sql로 SQLite 파일을 새로 만들어 쓰는 예시 DB. 금액은 모두 지어낸 것이다.
/// 실제 업무에서는 이 자리에 기관 DB 드라이버의 DbDataSource를 넣고, 조회 권한만 있는 계정을 쓴다.
/// </summary>
public sealed class SampleDb : DbDataSource
{
    readonly string _file;

    SampleDb(string file) => _file = file;

    public override string ConnectionString => "Data Source=:memory:";

    public static SampleDb Create()
    {
        string file = Path.GetFullPath("sample-biz.db");
        File.Delete(file);
        string script = File.ReadAllText("data/sample-biz.sql")
            .Replace("{올해}", $"{DateTime.Today.Year}")
            .Replace("{작년}", $"{DateTime.Today.Year - 1}");
        using var setup = new SqliteConnection($"Data Source={file};Pooling=False");
        setup.Execute(script);
        return new(file);
    }

    protected override DbConnection CreateDbConnection()
    {
        var conn = new SqliteConnection(ConnectionString);
        conn.StateChange += (_, change) =>
        {
            if (change.CurrentState != ConnectionState.Open) return;
            // 예시 파일을 '업무'라는 소유자 이름으로 붙인다. 그래서 업무.부서정보처럼 부를 수 있다
            conn.Execute("ATTACH DATABASE @file AS 업무", new { file = _file });
            // DB 쪽 마지막 방어선: 이 연결로는 무엇도 바꿀 수 없다. 실제 DB에서는 계정 권한이 맡는 일이다
            conn.Execute("PRAGMA query_only = 1");
        };
        return conn;
    }

    /// <summary>정식 부서 이름 목록. 모델이 적은 부서 이름이 진짜 있는지 견줄 때 쓴다.</summary>
    public async Task<IReadOnlySet<string>> GetDepartmentsAsync()
    {
        await using DbConnection conn = await OpenConnectionAsync();
        return (await conn.QueryAsync<string>("SELECT 부서명 FROM 업무.부서정보")).ToHashSet();
    }
}
