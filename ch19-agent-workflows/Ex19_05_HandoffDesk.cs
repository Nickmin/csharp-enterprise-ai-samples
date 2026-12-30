// 예제 19-5 · 접수 → 담당 상담 핸드오프
// 책: 19-03. 핸드오프·그룹 채팅·Magentic 오케스트레이션
// 필요: Ollama(도구 호출을 지원하는 모델). 넘기기는 도구 호출로 이루어진다. 작은 모델이 넘기지 못하면
//       OLLAMA_MODEL에 더 큰 모델을 넣는다
// 책과 다른 점: 계약 담당의 지침을 특정 시스템 이름 없이 '계약·입찰 절차'로 적었다
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch19;

internal static class Ex19_05
{
    public static async Task RunAsync()
    {
        IChatClient chat = LocalAi.CreateChatClient();

        AIAgent triage = chat.AsAIAgent(name: "Triage",
            instructions: "질문 용건을 파악해 알맞은 담당에게 넘긴다. 직접 답하지 않는다.",
            description: "접수 담당");
        AIAgent ruleDesk = chat.AsAIAgent(name: "RuleDesk",
            instructions: "회계·예산 규정을 근거와 함께 설명한다.", description: "규정 상담");
        AIAgent budgetDesk = chat.AsAIAgent(name: "BudgetDesk",
            instructions: "예산 집행·전용 절차를 안내한다.", description: "예산 상담");
        AIAgent contractDesk = chat.AsAIAgent(name: "ContractDesk",
            instructions: "계약·입찰 절차를 안내한다.", description: "계약 상담");

        Workflow desk = AgentWorkflowBuilder.CreateHandoffBuilderWith(triage)
            .WithHandoffs(triage, [ruleDesk, budgetDesk, contractDesk])   // 접수 → 담당
            .WithHandoffs([ruleDesk, budgetDesk, contractDesk], triage)   // 담당 → 접수
            .Build();

        await WorkflowConsole.StreamAsync(desk,
            new ChatMessage(ChatRole.User, "비목 사이에 예산을 옮기려면 어떤 절차를 밟아야 하나요?"));
    }
}
