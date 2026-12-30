// 예제 21-8 · 코드로 정의한 스킬
// 책: 21-05. Agent Skills로 업무 지식 묶기
// 필요: Ollama(도구 호출을 지원하는 모델)
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch21;

internal static class Ex21_08
{
    public static async Task RunAsync()
    {
        var regulationStore = new RegulationIndex();

        var budgetSkill = new AgentInlineSkill(
            name: "budget-transfer",
            description: "예산 전용 절차와 승인 단계를 안내한다. 예산 전용 문의에 사용한다.",
            instructions: "1) 전용 기준 자료를 확인한다 2) 승인 단계를 표로 안내한다")
            .AddResource("전용 기준", () => regulationStore.Get("예산 전용"));   // 그때그때 읽기

        var provider = new AgentSkillsProvider([budgetSkill], new AgentSkillsProviderOptions
        {
            DisableLoadSkillApproval = true,                   // 예제 21-7과 같은 까닭
            DisableReadSkillResourceApproval = true,
        });

        AIAgent agent = LocalAi.CreateChatClient().AsAIAgent(new ChatClientAgentOptions
        {
            Name = "FinanceHelper",
            ChatOptions = new() { Instructions = "재무 업무 도우미. 업무별 스킬을 활용한다." },
            AIContextProviders = [provider],
        });
        Console.WriteLine(await agent.RunAsync("비목 사이에 예산을 옮기려면 어떻게 해야 하나요?"));
    }
}
