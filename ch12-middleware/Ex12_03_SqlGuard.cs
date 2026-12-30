// 예제 12-3 · 금지된 SQL을 막고 루프를 멈추는 미들웨어
// 책: 12-03. 종료 조건과 보호 장치
// 필요: Ollama(도구 호출을 지원하는 모델)
// 조회 문장과 삭제 문장을 하나씩 시켜 통과와 차단을 함께 본다.
// 낱말만 보는 그물이라 완전하지 않다. DB 계정도 읽기 전용으로 둔다(16장)
using System.Text.RegularExpressions;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch12;

internal static class Ex12_03
{
    static readonly Regex Forbidden = new(
        @"\b(INSERT|UPDATE|DELETE|MERGE|DROP|ALTER|TRUNCATE|GRANT|EXEC)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    static async ValueTask<object?> SqlGuard(AIAgent agent, FunctionInvocationContext ctx,
        Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next,
        CancellationToken ct)
    {
        if (ctx.Function.Name == "RunSelect" &&
            ctx.Arguments.TryGetValue("sql", out object? sql) &&
            Forbidden.IsMatch(sql?.ToString() ?? ""))
        {
            ctx.Terminate = true;   // 도구 호출 루프를 여기서 끝낸다
            return "금지된 SQL입니다. 이 도구는 조회(SELECT)만 허용합니다.";
        }
        return await next(ctx, ct);
    }

    public static async Task RunAsync()
    {
        AIAgent agent = LocalAi.CreateChatClient()
            .AsAIAgent(instructions: "받은 SQL을 고치지 말고 그대로 조회 도구로 실행해.",
                       tools: [AIFunctionFactory.Create(new SampleBizTool().RunSelectAsync)])
            .AsBuilder()
            .Use(SqlGuard)
            .Build();

        string[] requests = ["SELECT 부서명, 집행률 FROM 업무.부서별집행", "DELETE FROM 업무.부서별집행"];
        foreach (string sql in requests)
        {
            AgentResponse answer = await agent.RunAsync($"이 SQL을 실행해 줘: {sql}");
            // 막힌 도구가 돌려준 글은 모델에 가지 않고 대화에 남는다
            object? blocked = answer.Messages.SelectMany(m => m.Contents)
                .OfType<FunctionResultContent>().LastOrDefault()?.Result;
            Console.WriteLine($"요청: {sql}\n답: {(answer.Text == "" ? $"(도구 호출을 멈춤) {blocked}" : answer.Text)}\n");
        }
    }
}
