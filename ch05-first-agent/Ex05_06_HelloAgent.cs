// 예제 5-6 · 첫 번째 에이전트 (지침 파일은 예제 5-5: Prompts/finance-helper.md)
// 책: 05-03. 첫 번째 에이전트 만들기
// 필요: Ollama
// 책과 다른 점: 질문 없이 Enter만 누르면 책의 질문을 쓴다
//
// 실행 결과(예제 5-7, 답은 모델에 따라 다릅니다)
//   질문> 출장 다녀와서 여비 정산은 어떻게 해요?
//   1. 출장 복귀 후 정해진 기한 안에 출장 결과와 증빙을 준비합니다.
//   2. 교통비·숙박비 영수증 등 실제 지출 증빙을 첨부합니다.
//   3. 여비 정산 지출결의를 작성해 결재를 올립니다.
//   기관마다 기한과 정액 기준이 다르니, 세부 기준은 「여비 규정」을 확인해야 합니다.
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OllamaSharp;

namespace BookSamples.Ch05;

internal static class Ex05_06
{
    public static async Task RunAsync()
    {
        AIAgent agent = CreateAgent();

        Console.Write("질문> ");
        string question = Console.ReadLine() ?? "";
        if (question.Trim() == "") question = "출장 다녀와서 여비 정산은 어떻게 해요?";
        AgentResponse response = await agent.RunAsync(question);
        Console.WriteLine(response.Text);
    }

    // 예제 5-8도 같은 에이전트를 쓰도록 따로 떼어 두었다
    internal static AIAgent CreateAgent()
    {
        IConfiguration config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true)
            .AddUserSecrets<Program>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        var endpoint = new Uri(config["AI:Internal:Endpoint"] ?? "http://localhost:11434");
        var model = config["AI:Internal:ChatModel"] ?? "qwen2.5:7b";

        IChatClient chatClient = new OllamaApiClient(endpoint, model);
        AIAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
        {
            Name = "FinanceHelper",
            Description = "재무 절차와 규정을 쉽게 설명하는 도우미",
            ChatOptions = new ChatOptions
            {
                Instructions = File.ReadAllText("Prompts/finance-helper.md"),
                Temperature = 0.2f,       // 낮을수록 답이 차분하고 일정해진다
                MaxOutputTokens = 2000    // 답의 최대 길이
            }
        });
        return agent;
    }
}
