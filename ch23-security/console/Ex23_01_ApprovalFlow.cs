// 예제 23-1 · 승인을 받아야 실행되는 도구
// 책: 23-02. 도구 승인으로 고위험 작업 통제하기
// 필요: Ollama(도구 호출을 지원하는 모델). 웹 화면의 [승인] 단추 대신 콘솔에서 묻는다
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch23;

internal static class Ex23_01
{
    public static async Task RunAsync()
    {
        IChatClient chat = LocalAi.CreateChatClient();
        var expenseService = new ExpenseService();

        AIFunction reject = AIFunctionFactory.Create(expenseService.RejectAsync,
            name: "RejectExpense", description: "지출결의를 반려 처리한다. 사유를 함께 받는다.");

        AIAgent agent = chat.AsAIAgent(name: "ExpenseDesk",
            instructions: "지출결의 처리를 돕는다. 처리 도구는 승인을 받은 뒤에만 실행된다.",
            tools: [new ApprovalRequiredAIFunction(reject)]);

        AgentSession session = await agent.CreateSessionAsync();
        AgentResponse res =
            await agent.RunAsync("2026-1187번 건을 증빙 누락으로 반려해 줘.", session);

        var requests = res.Messages.SelectMany(m => m.Contents)
                                  .OfType<ToolApprovalRequestContent>().ToList();
        while (requests.Count > 0)
        {
            var answers = requests.Select(r =>
            {
                var call = (FunctionCallContent)r.ToolCall;
                bool ok = AskUser($"{call.Name} 실행: {string.Join(", ", call.Arguments!)}");
                return new ChatMessage(ChatRole.User, [ok
                    ? r.CreateResponse(approved: true)
                    : r.CreateResponse(approved: false,
                                       reason: "사용자가 거절함. 다시 시도하지 말 것.")]);
            }).ToList();

            res = await agent.RunAsync(answers, session);           // 승인 결과를 돌려준다
            requests = res.Messages.SelectMany(m => m.Contents)
                                   .OfType<ToolApprovalRequestContent>().ToList();
        }
        Console.WriteLine(res.Text);
    }

    // ── 책에는 이름만 나오는 부분 ──

    static bool AskUser(string what)
    {
        Console.Write($"[승인 요청] {what}\n실행하려면 y> ");
        return Console.ReadLine()?.Trim().ToLowerInvariant() == "y";
    }

    // 실제로는 업무시스템에 반려를 기록하는 자리
    sealed class ExpenseService
    {
        public Task<string> RejectAsync(string expenseNo, string reason)
        {
            Console.WriteLine($"  [실행됨] {expenseNo} 반려, 사유: {reason}");
            return Task.FromResult($"{expenseNo} 반려 처리 완료");
        }
    }
}
