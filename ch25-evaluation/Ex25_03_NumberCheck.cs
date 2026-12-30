// 예제 25-3 · 지어낸 숫자 점검 — 답의 숫자는 모두 자료에 있어야 한다
// 책: 25-02. 로컬 평가기와 사용자 지정 평가
// AI 서버는 필요 없다. 자료의 숫자로 답하는 모델과 지어내는 모델을 견주어 본다
using System.Text.RegularExpressions;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch25;

internal static class Ex25_03
{
    public static async Task RunAsync()
    {
        EvalCheck noInventedNumbers = FunctionEvaluator.Create("no_invented_numbers",
            (EvalItem item) =>
            {
                // 자료: 모델의 답을 뺀 대화의 글자와, 도구가 돌려준 결과
                string source = string.Join("\n", item.Conversation
                    .Where(m => m.Role != ChatRole.Assistant)
                    .SelectMany(m => m.Contents)
                    .Select(c => c is FunctionResultContent tool
                        ? tool.Result?.ToString() : c.ToString()));
                var numbers = Regex.Matches(item.Response, @"\d[\d,]{3,}")   // 네 자리 이상
                                   .Select(m => m.Value.Replace(",", ""));
                return numbers.All(n => source.Replace(",", "").Contains(n));
            });

        const string question = "자료: 홍보부서 집행액 37,800,000원. 홍보부서가 얼마를 썼는지 알려줘.";
        string[] replies = ["홍보부서는 37,800,000원을 썼습니다.", "홍보부서는 41,250,000원을 썼습니다."];
        foreach (string reply in replies)
        {
            AIAgent agent = new ScriptedChatClient(reply).AsAIAgent(name: "FinanceHelper");
            AgentEvaluationResults r = await agent.EvaluateAsync([question], new LocalEvaluator(noInventedNumbers));
            Console.WriteLine($"[{(r.Passed == r.Total ? "통과" : "실패")}] {reply}");
        }
    }
}
