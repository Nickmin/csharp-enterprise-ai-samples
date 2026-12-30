// 예제 25-5 · Foundry 평가기로 심사하기
// 책: 25-04. Microsoft Foundry 평가기
// 필요: Microsoft Foundry 프로젝트(FOUNDRY_PROJECT_ENDPOINT, FOUNDRY_MODEL)와 Azure 로그인
using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;
using FoundryEvals = Microsoft.Agents.AI.Foundry.FoundryEvals;

namespace BookSamples.Ch25;

internal static class Ex25_05
{
    public static async Task RunAsync()
    {
        string deploymentName = SampleEnv.Require("FOUNDRY_MODEL");
        AIProjectClient projectClient = new(new Uri(SampleEnv.Require("FOUNDRY_PROJECT_ENDPOINT")), new DefaultAzureCredential());
        AIAgent agent = projectClient.AsAIAgent(deploymentName, name: "FinanceHelper",
            instructions: "너는 재무 절차를 설명하는 도우미야. 순서를 지켜 답해.");

        FoundryEvals evaluator = new(projectClient, deploymentName,
            FoundryEvals.Relevance, FoundryEvals.Coherence);

        AgentEvaluationResults r = await agent.EvaluateAsync(
            ["예산 전용 절차를 설명해 줘.", "출장 여비 정산 절차 알려줘"], evaluator);

        Console.WriteLine($"통과 {r.Passed}/{r.Total}");
        if (r.ReportUrl is not null) Console.WriteLine($"보고서: {r.ReportUrl}");
    }
}
