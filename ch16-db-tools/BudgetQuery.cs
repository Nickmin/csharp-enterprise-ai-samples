// 예제 16-5 · 조건을 확인하고 검증된 틀로 조회하기
// 책: 16-04. AI는 조회 조건만 만들기
using System.Data.Common;
using Dapper;
using Microsoft.Agents.AI;

namespace BookSamples.Ch16;

public sealed class BudgetQuery(AIAgent filterAgent, DbDataSource db,
    IReadOnlySet<string> departments)
{
    public async Task<string> AskAsync(string question)
    {
        var res = await filterAgent.RunAsync<BudgetFilter>(question);
        BudgetFilter f = res.Result;

        // ① AI가 채운 양식도 외부 입력이다. 프로그램이 한 칸씩 확인한다
        if (f.View == BudgetView.해당없음) return "예산 조회로 답할 수 없는 질문입니다.";
        if (f.Department is { } name && !departments.Contains(name))
            return $"‘{name}’ 부서를 찾지 못했습니다. 정식 이름으로 다시 물어 주세요.";
        int year = f.Year ?? DateTime.Today.Year;
        int top = Math.Clamp(f.Top ?? 20, 1, 200);

        // ② SQL은 사람이 검증한 틀에서 꺼내고, 값은 바인딩 변수로 넘긴다
        string sql = TemplateFor(f.View).Replace("{상위개수}", top.ToString());
        await using DbConnection conn = await db.OpenConnectionAsync();  // 읽기 전용 계정
        var rows = (await conn.QueryAsync(new CommandDefinition(
            sql, new { 연도 = year, 부서 = f.Department }, commandTimeout: 60))).ToList();

        // ③ 어떤 조건으로 조회했는지 함께 적는다. 사람은 이 줄부터 확인한다
        var used = $"{year}년 · {f.Department ?? "모든 부서"} · {f.View} · {top}건까지";
        return $"조회 조건: {used}\n\n{ResultTable.ToMarkdown(rows, maxRows: 30)}";
    }

    private static string TemplateFor(BudgetView view) => view switch
    {
        BudgetView.부서별집행률 => QueryTemplates.부서별집행률,
        BudgetView.비목별집행 => QueryTemplates.비목별집행,
        BudgetView.월별추이 => QueryTemplates.월별추이,
        _ => throw new ArgumentOutOfRangeException(nameof(view)),
    };
}
