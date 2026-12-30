// 예제 11-2 · 오늘 날짜와 회계연도를 알려 주는 공급자
// 책: 11-02. 사용자 지정 컨텍스트 공급자 만들기
// 필요: Ollama
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch11;

public sealed class FiscalCalendarProvider : AIContextProvider
{
    protected override ValueTask<AIContext> ProvideAIContextAsync(
        InvokingContext context, CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        string dept = context.Session?.StateBag.GetValue<string>("Department")
                      ?? "(알 수 없음)";

        string note =
            $"오늘은 {today:yyyy-MM-dd}이고 회계연도는 {today.Year}년(1월~12월)이다. " +
            "'올해', '지난달', '이번 분기'는 이 날짜를 기준으로 해석한다. " +
            $"질문한 직원의 부서는 {dept}이다. '우리 부서'는 이 부서를 뜻한다.";

        return ValueTask.FromResult(new AIContext { Instructions = note });
    }
}

internal static class Ex11_02
{
    public static async Task RunAsync()
    {
        AIAgent agent = LocalAi.CreateChatClient().AsAIAgent(new ChatClientAgentOptions
        {
            ChatOptions = new() { Instructions = "너는 재무 도우미야. 한 문장으로 답해." },
            AIContextProviders = [new FiscalCalendarProvider()]
        });
        AgentSession session = await agent.CreateSessionAsync();
        session.StateBag.SetValue("Department", "홍보부서");   // 실제로는 로그인 정보에서 넣는다
        Console.WriteLine(await agent.RunAsync("오늘은 며칠이고, 우리 부서는 어디인가요?", session));
    }
}
