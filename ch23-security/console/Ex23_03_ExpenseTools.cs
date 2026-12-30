// 예제 23-3 · 도구 안에서 사용자 권한 확인하기
// 책: 23-03. 사용자 인증과 도구별 권한
// AI 서버는 필요 없다. 도구를 직접 불러, 묻는 사람에 따라 답이 달라지는지 본다
using System.ComponentModel;

namespace BookSamples.Ch23;

public sealed class ExpenseTools(IUserContext user, BizQueryTool biz)
{
    [Description("지출결의 한 건의 상세 내역을 조회한다. 본인 부서 건만 볼 수 있다.")]
    public async Task<string> GetExpenseDetailAsync(
        [Description("지출결의 번호")] string expenseNo)
    {
        if (!user.HasPermission("fin.view"))
            return "권한이 없습니다. 재무 조회 권한(fin.view)이 필요합니다.";

        string? dept = await biz.GetDeptOfExpenseAsync(expenseNo);
        if (dept != user.DeptCode && !user.HasPermission("fin.view.all"))
            return "다른 부서의 지출결의는 조회할 수 없습니다.";

        return await biz.GetExpenseDetailAsync(expenseNo);
    }
}

// ── 책에는 이름만 나오는 부분 ──

/// <summary>지금 묻는 사람. 모델이 아니라 로그인 정보에서 만든다. 그래야 "나는 관리자야"라는 말에 속지 않는다.</summary>
public interface IUserContext
{
    string DeptCode { get; }
    bool HasPermission(string permission);
}

/// <summary>16장의 읽기 전용 조회 도구에 지출결의 조회 두 가지를 더한 모양. 여기서는 DB 대신 지어낸 자료 한 건을 쓴다.</summary>
public sealed class BizQueryTool
{
    static readonly Dictionary<string, (string Dept, string Detail)> Rows = new()
    {
        ["2026-1187"] = ("A10", "사무용품 구매 450,000원"),
    };

    public Task<string?> GetDeptOfExpenseAsync(string expenseNo) =>
        Task.FromResult(Rows.TryGetValue(expenseNo, out var row) ? row.Dept : null);

    public Task<string> GetExpenseDetailAsync(string expenseNo) =>
        Task.FromResult(Rows.TryGetValue(expenseNo, out var row) ? $"{expenseNo}: {row.Detail}" : $"{expenseNo}: 없는 번호입니다.");
}

internal sealed record DemoUser(string Who, string DeptCode, params string[] Permissions) : IUserContext
{
    public bool HasPermission(string permission) => Permissions.Contains(permission);
}

internal static class Ex23_03
{
    public static async Task RunAsync()
    {
        DemoUser[] visitors =
        [
            new("같은 부서지만 권한이 없는 직원", "A10"),
            new("같은 부서 직원", "A10", "fin.view"),
            new("다른 부서 직원", "A20", "fin.view"),
            new("모든 부서를 보는 담당자", "A20", "fin.view", "fin.view.all"),
        ];
        foreach (DemoUser visitor in visitors)
        {
            var tools = new ExpenseTools(visitor, new BizQueryTool());
            Console.WriteLine($"{visitor.Who} → {await tools.GetExpenseDetailAsync("2026-1187")}");
        }
    }
}
