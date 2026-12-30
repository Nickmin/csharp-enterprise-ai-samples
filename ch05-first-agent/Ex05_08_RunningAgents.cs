// 예제 5-8 · 한 번에 받기와 흘려 받기
// 책: 05-04. 에이전트 실행과 스트리밍 응답
// 필요: Ollama
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch05;

internal static class Ex05_08
{
    public static async Task RunAsync()
    {
        AIAgent agent = Ex05_06.CreateAgent();

        const string Question = "출장 여비 정산 절차를 알려줘.";

        // ① 한 번에 받기 — 답 전체와 사용량 정보를 함께 받는다
        AgentResponse response = await agent.RunAsync(Question);
        Console.WriteLine(response.Text);
        Console.WriteLine($"입력 {response.Usage?.InputTokenCount} 토큰, " +
                          $"출력 {response.Usage?.OutputTokenCount} 토큰");

        // ② 흘려 받기 — 시간 제한과 최대 길이를 정해 두고 조각마다 출력한다
        using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(5));
        var runOptions = new ChatClientAgentRunOptions(
            new ChatOptions { MaxOutputTokens = 8000 });

        await foreach (AgentResponseUpdate update in
            agent.RunStreamingAsync(Question, options: runOptions,
                                    cancellationToken: cts.Token))
        {
            Console.Write(update.Text);
        }
        Console.WriteLine();
    }
}
