// 예제 19-2 · 순차·동시 오케스트레이션 한 줄로 만들기
// 책: 19-02. 순차·동시 오케스트레이션
// 필요: Ollama. 19-2를 실행하면 순차 쪽을 돌린다. 동시 쪽의 결과 받기는 예제 19-3에 있다
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch19;

internal static class Ex19_02
{
    // 순차: 초안 → 검토 → 다듬기
    static Workflow BuildSequential(IChatClient chat)
    {
        var (drafter, reviewer, polisher) = ReportTeam.Create(chat);
        Workflow sequential = AgentWorkflowBuilder.BuildSequential(
            [drafter, reviewer, polisher]);
        return sequential;
    }

    // 동시: 같은 질문을 세 관점에서
    internal static Workflow BuildConcurrent(IChatClient chat)
    {
        AIAgent budgetView = chat.AsAIAgent(name: "Budget",
            instructions: "예산 집행 관점에서만 의견을 낸다.");
        AIAgent ruleView = chat.AsAIAgent(name: "Rule",
            instructions: "규정 위반 가능성 관점에서만 의견을 낸다.");
        AIAgent auditView = chat.AsAIAgent(name: "Audit",
            instructions: "감사 지적 가능성 관점에서만 의견을 낸다.");

        Workflow concurrent = AgentWorkflowBuilder.BuildConcurrent(
            [budgetView, ruleView, auditView]);
        return concurrent;
    }

    public static Task RunAsync() => WorkflowConsole.StreamAsync(
        BuildSequential(LocalAi.CreateChatClient()),
        new ChatMessage(ChatRole.User, File.ReadAllText("data/집행자료.md")));
}
