// 16장 예제를 돌려 보는 코드. 가상 업무 DB(SampleDb)를 쓰므로 따로 설치할 것이 없다
using System.Data.Common;
using Dapper;
using Microsoft.Agents.AI;

namespace BookSamples.Ch16;

internal static class Ex16_01
{
    // AI 서버는 필요 없다. 모델이 도구에 넘길 만한 SQL을 직접 넣어 본다
    public static async Task RunAsync()
    {
        await using SampleDb db = SampleDb.Create();
        var tool = new BizQueryTool(db, new ConsoleSqlAudit());
        Console.WriteLine(await tool.RunSelectAsync("SELECT 부서코드, 부서명 FROM 업무.부서정보 ORDER BY 부서코드; -- 부서 목록"));
        Console.WriteLine(await tool.RunSelectAsync("DELETE FROM 업무.부서정보"));

        // 코드의 검사를 일부러 건너뛰어도 DB가 한 번 더 막는다
        try
        {
            await using DbConnection conn = await db.OpenConnectionAsync();
            await conn.ExecuteAsync("DELETE FROM 업무.부서정보");
        }
        catch (DbException ex)
        {
            Console.WriteLine($"DB가 거절했습니다: {ex.Message}");
        }
    }
}

internal static class Ex16_02
{
    // AI 서버도 DB도 필요 없다
    public static Task RunAsync()
    {
        string[] samples =
        [
            "SELECT 부서명 FROM 업무.부서정보",
            "WITH d AS (SELECT * FROM 업무.부서정보) SELECT * FROM d;",
            "/* SELECT */ UPDATE 업무.부서정보 SET 부서명 = 'X'",
            "SELECT 1; DROP TABLE 업무.부서정보",
            "SELECT 1; SELECT 2",
            "SELECT /* 확인용 */ CARD_NO FROM 업무.집행내역",
        ];
        foreach (string sql in samples)
            Console.WriteLine($"{sql}\n  → {SqlRules.DenyReason(sql) ?? "통과"}");
        return Task.CompletedTask;
    }
}

internal static class Ex16_03
{
    // AI 서버는 필요 없다. 사람이 검증한 틀에 연도와 부서만 넣는다
    public static async Task RunAsync()
    {
        await using SampleDb db = SampleDb.Create();
        await using DbConnection conn = await db.OpenConnectionAsync();
        string sql = QueryTemplates.부서별집행률.Replace("{상위개수}", "10");
        foreach (string? dept in new[] { null, "교육부서" })
        {
            var rows = (await conn.QueryAsync(sql, new { 연도 = DateTime.Today.Year, 부서 = dept })).ToList();
            Console.WriteLine($"[{dept ?? "모든 부서"}]\n{ResultTable.ToMarkdown(rows, maxRows: 10)}");
        }
    }
}

internal static class Ex16_04
{
    // 필요: Ollama. 모델은 답도 SQL도 쓰지 않고 양식만 채운다
    public static async Task RunAsync()
    {
        AIAgent filterAgent = FilterAgent.Create(LocalAi.CreateChatClient());
        string[] questions =
        [
            "올해 부서별 집행률 상위 3건 보여 줘",
            "홍보부서 최근 3개월 집행 추이 알려 줘",
            "출장비 정산 절차가 뭐야?",
        ];
        foreach (string question in questions)
        {
            AgentResponse<BudgetFilter> filled = await filterAgent.RunAsync<BudgetFilter>(question);
            BudgetFilter f = filled.Result;
            Console.WriteLine($"질문: {question}");
            Console.WriteLine($"  조회 {f.View}, 연도 {Show(f.Year)}, 부서 {Show(f.Department)}, 건수 {Show(f.Top)}");
        }
    }

    static string Show(object? value) => value?.ToString() ?? "(없음)";
}

internal static class Ex16_05
{
    // AI 서버는 필요 없다. 모델이 채운 양식을 흉내 내, 이상한 값이 와도 프로그램이 걸러 내는지 본다.
    // 진짜 모델로 쓰려면 FilterAgent.Create에 LocalAi.CreateChatClient()를 넘긴다(예제 16-4)
    public static async Task RunAsync()
    {
        await using SampleDb db = SampleDb.Create();
        IReadOnlySet<string> departments = await db.GetDepartmentsAsync();

        (string Question, string FilledForm)[] cases =
        [
            ("올해 부서별 집행률 상위 2건 보여 줘", """{"view":"부서별집행률","year":null,"department":null,"top":2}"""),
            ("홍보부서 집행 추이 알려 줘", """{"view":"월별추이","year":null,"department":"홍보부서","top":null}"""),
            ("작년에 어디에 많이 썼어? 십만 건 보여 줘", $$"""{"view":"비목별집행","year":{{DateTime.Today.Year - 1}},"department":null,"top":100000}"""),
            ("홍보부 집행률은?", """{"view":"부서별집행률","year":null,"department":"홍보부","top":null}"""),
            ("출장비 정산 절차가 뭐야?", """{"view":"해당없음","year":null,"department":null,"top":null}"""),
        ];
        foreach (var (question, filledForm) in cases)
        {
            var query = new BudgetQuery(FilterAgent.Create(new ScriptedChatClient(filledForm)), db, departments);
            Console.WriteLine($"질문: {question}\n{await query.AskAsync(question)}\n");
        }
    }
}
