// 예제 16-4 · AI가 채울 조회 신청서
// 책: 16-04. AI는 조회 조건만 만들기
using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch16;

// 고를 수 있는 조회는 여기 적힌 것뿐이다
public enum BudgetView { 부서별집행률, 비목별집행, 월별추이, 해당없음 }

public sealed class BudgetFilter
{
    [Description("질문에 맞는 조회. 예산·집행 질문이 아니면 해당없음")]
    public BudgetView View { get; set; }

    [Description("회계연도. 질문에 없으면 null")]
    public int? Year { get; set; }

    [Description("부서 이름. 질문에 없으면 null")]
    public string? Department { get; set; }

    [Description("위에서 몇 건. 질문에 없으면 null. ‘3개월’은 기간이지 건수가 아니다")]
    public int? Top { get; set; }
}

public static class FilterAgent
{
    public static AIAgent Create(IChatClient internalClient) => internalClient.AsAIAgent(
        name: "BudgetFilter",
        instructions: """
            질문에서 조회 조건만 뽑아 양식을 채운다. 답이나 SQL은 쓰지 않는다.
            질문에 없는 조건은 짐작하지 말고 null로 둔다.
            """);
}
