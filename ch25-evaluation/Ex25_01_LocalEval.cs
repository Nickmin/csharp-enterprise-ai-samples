// 예제 25-1 · 로컬 평가기로 질문 목록 점검하기
// 책: 25-02. 로컬 평가기와 사용자 지정 평가
// 필요: Ollama
//
// 실행 결과(예제 25-2, 모델에 따라 다릅니다)
//   통과 2/3
//     [통과] 업무추진비로 직원 생일… keyword_check
//     [통과] 업무추진비로 직원 생일… non_empty
//     [통과] 업무추진비로 직원 생일… no_refusal
//     [실패] 출장 여비 정산 절차 … keyword_check
//     ...
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch25;

internal static class Ex25_01
{
    public static async Task RunAsync()
    {
        AIAgent agent = LocalAi.CreateChatClient().AsAIAgent(name: "FinanceHelper",
            instructions: "너는 재무 도우미야. 두 문장으로 답하고, 끝에 '근거: '로 시작하는 줄을 붙여.");

        EvalCheck hasSource = EvalChecks.KeywordCheck("근거");          // 근거 표시가 있는가
        EvalCheck notEmpty = EvalChecks.NonEmpty(minLength: 20);
        EvalCheck noRefusal = FunctionEvaluator.Create("no_refusal", (string response) =>
            !response.Contains("답변할 수 없", StringComparison.Ordinal));

        LocalEvaluator evaluator = new(hasSource, notEmpty, noRefusal);

        string[] questions =
        [
            "업무추진비로 직원 생일 선물을 사도 되나요?",
            "출장 여비 정산 절차 알려줘",
            "예산 전용은 누가 승인하나요?",
        ];

        AgentEvaluationResults results = await agent.EvaluateAsync(questions, evaluator);
        Console.WriteLine($"통과 {results.Passed}/{results.Total}");
        for (int i = 0; i < results.Items.Count; i++)
            foreach (var m in results.Items[i].Metrics)
            {
                bool failed = m.Value.Interpretation?.Failed == true;
                string q = questions[i][..12];
                Console.WriteLine($"  [{(failed ? "실패" : "통과")}] {q}… {m.Key}");
            }
    }
}
