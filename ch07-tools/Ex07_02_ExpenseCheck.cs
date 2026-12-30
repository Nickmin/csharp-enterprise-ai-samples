// 예제 7-2 · 지출 점검 결과를 양식으로 받기
// 책: 07-02. 구조적 출력으로 결과 받기
// 필요: Ollama
using System.ComponentModel;
using Microsoft.Agents.AI;

namespace BookSamples.Ch07;

internal static class Ex07_02
{
    public static async Task RunAsync()
    {
        AIAgent agent = LocalAi.CreateFinanceHelper();

        AgentResponse<ExpenseCheck> response = await agent.RunAsync<ExpenseCheck>(
            "법인카드로 토요일 23시 40분에 음식점에서 32만 원을 결제했어. 점검해 줘.");

        ExpenseCheck check = response.Result;
        Console.WriteLine($"위험도: {check.Risk}");
        Console.WriteLine($"근거: {check.Article ?? "(근거 없음)"}");
        foreach (string point in check.CheckPoints)
            Console.WriteLine($" - 확인할 점: {point}");
    }
}

public sealed class ExpenseCheck
{
    [Description("규정 위반 가능성: 없음, 낮음, 높음 중 하나")]
    public string Risk { get; set; } = "";

    [Description("판단 근거가 된 규정 조항. 근거가 없으면 null")]
    public string? Article { get; set; }

    [Description("담당자가 확인할 점, 최대 3개")]
    public List<string> CheckPoints { get; set; } = [];
}
