// 예제 22-4 · 오케스트레이션 안에서 에이전트 부르기
// 책: 22-03. Azure Functions와 지속성 에이전트
// 예제 22-3과 한 앱이다. 이 함수를 시작하는 입구(HTTP나 타이머 트리거)는 쓰는 곳에 맞게 따로 붙인다
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.DurableTask;
using Microsoft.Azure.Functions.Worker;
using Microsoft.DurableTask;

namespace BookSamples.Ch22.Functions;

public sealed record Draft(string Text);

public static class ReportOrchestration
{
    // 단계가 끝날 때마다 결과가 저장된다. 중간에 멈추면 끝난 단계는 저장된 결과로 건너뛰고 이어 간다
    [Function(nameof(DraftAndRefine))]
    public static async Task<string> DraftAndRefine(
        [OrchestrationTrigger] TaskOrchestrationContext context)
    {
        DurableAIAgent writer = context.GetAgent("Writer");
        AgentSession session = await writer.CreateSessionAsync();

        AgentResponse<Draft> first = await writer.RunAsync<Draft>(
            message: "3분기 집행 현황 보고서 초안을 써 줘.", session: session);
        AgentResponse<Draft> refined = await writer.RunAsync<Draft>(
            message: $"숫자를 다시 확인하고 다듬어 줘: {first.Result.Text}", session: session);
        return refined.Result.Text;
    }
}
