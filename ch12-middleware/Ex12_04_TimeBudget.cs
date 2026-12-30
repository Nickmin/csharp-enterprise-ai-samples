// 예제 12-4 · 질문 하나에 180초 제한 두기
// 책: 12-03. 종료 조건과 보호 장치
// AI 서버는 필요 없다. 5초 걸리는 가짜 모델에 1초 제한을 두어 중단되는 모습을 본다
// 책과 다른 점: 시험할 때 줄일 수 있도록 180초를 Budget으로 빼 두었다
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch12;

internal static class Ex12_04
{
    static TimeSpan Budget { get; set; } = TimeSpan.FromSeconds(180);

    static async Task<AgentResponse> TimeBudget(IEnumerable<ChatMessage> messages,
        AgentSession? session, AgentRunOptions? options, AIAgent inner, CancellationToken ct)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(Budget);
        try
        {
            return await inner.RunAsync(messages, session, options, cts.Token);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            return new AgentResponse(new ChatMessage(ChatRole.Assistant,
                "처리 시간이 길어 중단했습니다. 기간이나 부서를 좁혀 다시 질문해 주세요."));
        }
    }

    public static async Task RunAsync()
    {
        Budget = TimeSpan.FromSeconds(1);
        AIAgent agent = new ScriptedChatClient("늦게 나온 답") { Delay = TimeSpan.FromSeconds(5) }
            .AsAIAgent(name: "SlowAgent")
            .AsBuilder()
            .Use(TimeBudget, null)
            .Build();
        Console.WriteLine(await agent.RunAsync("지난 10년 집행 내역을 모두 정리해 줘."));
    }
}
