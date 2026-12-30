// 예제 25-4 · 기대 출력과 함께 회귀 시험 돌리기
// 책: 25-03. 기대 출력으로 회귀 테스트하기
// 필요: Ollama. 답은 물을 때마다 조금씩 다르므로 질문마다 세 번씩 묻는다
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch25;

internal static class Ex25_04
{
    public static async Task RunAsync()
    {
        AIAgent agent = LocalAi.CreateChatClient().AsAIAgent(name: "FinanceHelper",
            instructions: $"너는 재무 도우미야. 두 문장으로 답해. 자료가 없는 해를 물으면 '0건'이라고 답해. 올해는 {DateTime.Today.Year}년이다.");

        string[] questions =
        [
            "법인카드를 밤 11시에 써도 규정에 맞나요?",
            "2099년 지출결의 보여줘",
        ];
        string[] expected =
        [
            "법인카드",        // 규정 근거로 답해야 한다
            "0건",            // 없는 해의 자료는 0건이라고 말해야 한다
        ];

        LocalEvaluator evaluator = new(
            EvalChecks.ContainsExpected(),
            EvalChecks.NonEmpty(),
            FunctionEvaluator.Create("no_sample_table", (string response, string? exp) =>
                exp != "0건" || !response.Contains("|---")));   // 0건이면 표를 지어내지 않는다

        AgentEvaluationResults r = await agent.EvaluateAsync(
            questions, evaluator, expectedOutput: expected, numRepetitions: 3);
        Console.WriteLine($"회귀 시험 통과 {r.Passed}/{r.Total}");
    }
}
