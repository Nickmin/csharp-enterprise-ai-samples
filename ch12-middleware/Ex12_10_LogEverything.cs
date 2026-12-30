// 예제 12-10 · 로그로 내용까지 남기기(개발·시험용)
// 책: 12-06. 모델에 보낸 내용 그대로 보기
// 필요: Ollama. 가장 낮은 단계(Trace)로 낮추면 질문과 답이 로그에 그대로 남는다. 운영에서는 쓰지 않는다
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace BookSamples.Ch12;

internal static class Ex12_10
{
    public static async Task RunAsync()
    {
        IChatClient chat = LocalAi.CreateChatClient();

        // using으로 닫아야 쌓인 로그가 화면에 모두 나온다
        using ILoggerFactory logs = LoggerFactory.Create(b => b
            .AddSimpleConsole()
            .AddFilter("Microsoft.Extensions.AI", LogLevel.Trace));   // 내용까지 남긴다

        IChatClient logged = chat.AsBuilder().UseLogging(logs).Build();
        AIAgent agent = logged.AsAIAgent(instructions: "너는 재무 도우미야. 한 문장으로 답해.");
        Console.WriteLine(await agent.RunAsync("예산 전용이 뭐예요?"));
    }
}
