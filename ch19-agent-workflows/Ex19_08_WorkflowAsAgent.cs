// 예제 19-8 · 워크플로를 에이전트처럼 쓰기
// 책: 19-04. 워크플로를 에이전트로 노출하기
// 필요: Ollama
// 책과 다른 점: 숫자를 지어내지 않도록 첫 질문에 자료(data/집행자료.md)를 붙인다
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;

namespace BookSamples.Ch19;

internal static class Ex19_08
{
    public static async Task RunAsync()
    {
        var (drafter, reviewer, polisher) = ReportTeam.Create(LocalAi.CreateChatClient());
        Workflow reportFlow = AgentWorkflowBuilder.BuildSequential([drafter, reviewer, polisher]);

        AIAgent reportAgent = reportFlow.AsAIAgent("report-team", "보고서팀");

        // 이제 평범한 에이전트처럼 쓴다
        AgentSession session = await reportAgent.CreateSessionAsync();
        AgentResponse first = await reportAgent.RunAsync(
            "3분기 집행 현황 보고서를 써 줘.\n" + File.ReadAllText("data/집행자료.md"), session);
        Console.WriteLine($"[첫 답]\n{first.Text}\n");
        AgentResponse second =
            await reportAgent.RunAsync("숫자는 백만 원 단위로 바꿔 줘.", session);
        Console.WriteLine($"[고친 답]\n{second.Text}");
    }
}
