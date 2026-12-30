// 예제 10-4 · 압축 파이프라인을 단 에이전트
// 책: 10-04. 압축으로 컨텍스트 관리하기
// 필요: Ollama
#pragma warning disable MAAI001   // 압축은 실험 단계
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Compaction;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch10;

internal static class Ex10_04
{
    public static async Task RunAsync()
    {
        IChatClient chatClient = LocalAi.CreateChatClient();
        IChatClient summarizer = chatClient;   // 요약도 같은 사내 모델에게 맡긴다

        PipelineCompactionStrategy compaction = new(
            // ① 오래된 도구 결과 접기
            new ToolResultCompactionStrategy(CompactionTriggers.MessagesExceed(10)),
            // ② 길어지면 요약
            new SummarizationCompactionStrategy(summarizer, CompactionTriggers.TokensExceed(6_000)),
            // ③ 최근 8회만 유지
            new SlidingWindowCompactionStrategy(CompactionTriggers.TurnsExceed(8)),
            // ④ 최후의 자르기
            new TruncationCompactionStrategy(CompactionTriggers.TokensExceed(24_000)));

        AIAgent agent = chatClient
            .AsBuilder()
            .UseAIContextProviders(new CompactionProvider(compaction))
            .BuildAIAgent(new ChatClientAgentOptions
            {
                Name = "FinanceHelper",
                ChatOptions = new() { Instructions = "너는 재무 도우미야." }
            });

        AgentSession session = await agent.CreateSessionAsync();
        foreach (string question in new[] { "예산 전용이 뭐예요?", "예산 이월과는 어떻게 달라요?" })
            Console.WriteLine(await agent.RunAsync(question, session));
    }
}
