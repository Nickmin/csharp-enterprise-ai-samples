// 예제 12-5 · 거부 답변을 잡아 다시 묻고, 안 되면 사실만 출력
// 책: 12-04. 예외 처리와 결과 재정의
// AI 서버는 필요 없다. 거부하는 답을 내놓는 가짜 모델로 두 단계를 모두 본다
using System.Text.RegularExpressions;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch12;

internal static class Ex12_05
{
    static readonly Regex Refusal = new("접속할 수 없|권한이 없|제공되지 않|기능이 없");

    static async Task<AgentResponse> RefusalGuard(IEnumerable<ChatMessage> messages,
        AgentSession? session, AgentRunOptions? options, AIAgent inner, CancellationToken ct)
    {
        AgentResponse first = await inner.RunAsync(messages, session, options, ct);
        if (!Refusal.IsMatch(first.Text)) return first;

        // 1단: 교정 지시를 붙여 한 번 더 (기록이 남지 않게 세션 없이)
        var retry = messages.Append(new ChatMessage(ChatRole.User,
            "앞의 답에 거부 문구가 있었다. 제공된 결과표만 근거로 사실대로 다시 답하라."));
        AgentResponse second = await inner.RunAsync(retry, session: null, options, ct);
        if (!Refusal.IsMatch(second.Text)) return second;

        // 2단: 그래도 안 되면 프로그램이 결과표의 사실을 직접 출력한다
        return new AgentResponse(
            new ChatMessage(ChatRole.Assistant, ResultTable.ToPlainText()));
    }

    public static async Task RunAsync()
    {
        const string refuse = "저는 데이터베이스에 접속할 수 없습니다.";
        await TryAsync("다시 물으니 제대로 답한 경우(1단)", refuse, "홍보부서의 집행률은 42.0%입니다.");
        await TryAsync("두 번 다 거부한 경우(2단)", refuse, refuse);
    }

    static async Task TryAsync(string title, params string[] scriptedReplies)
    {
        AIAgent agent = new ScriptedChatClient(scriptedReplies)
            .AsAIAgent(name: "FinanceHelper")
            .AsBuilder()
            .Use(RefusalGuard, null)
            .Build();
        Console.WriteLine($"[{title}]\n{await agent.RunAsync("홍보부서 집행률 알려줘.")}\n");
    }

    // 책에는 이름만 나오는 부분: 이번 질문의 조회 결과표
    static class ResultTable
    {
        public static string ToPlainText() => $"조회 결과를 그대로 보여 드립니다.\n\n{SampleBizTool.ExecutionTable}";
    }
}
