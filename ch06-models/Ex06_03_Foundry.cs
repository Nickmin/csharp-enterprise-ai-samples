// 예제 6-3 · Foundry 프로젝트의 모델로 에이전트 만들기
// 책: 06-03. Microsoft Foundry 연결
// 필요: Microsoft Foundry 프로젝트(FOUNDRY_PROJECT_ENDPOINT, FOUNDRY_MODEL)와 Azure 로그인(az login)
using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;

namespace BookSamples.Ch06;

internal static class Ex06_03
{
    public static async Task RunAsync()
    {
        var endpoint = SampleEnv.Require("FOUNDRY_PROJECT_ENDPOINT");
        var model = Environment.GetEnvironmentVariable("FOUNDRY_MODEL") ?? "gpt-5.4-mini";

        // 인증은 키가 아니라 Entra ID 로그인으로 한다. 그래서 소스에도 설정에도 비밀값이 없다
        AIAgent agent = new AIProjectClient(new Uri(endpoint), new DefaultAzureCredential())
            .AsAIAgent(model: model,
                       instructions: "너는 재무 절차를 설명하는 도우미야.",
                       name: "FinanceHelper");

        Console.WriteLine(await agent.RunAsync("예산 이월은 어떤 경우에 하나요?"));
    }
}
