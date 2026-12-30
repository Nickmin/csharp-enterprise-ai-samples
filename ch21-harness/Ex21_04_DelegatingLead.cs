// 예제 21-4 · 일을 맡을 에이전트를 붙인 주 에이전트
// 책: 21-03. 백그라운드 에이전트로 작업 위임하기
// 필요: Ollama(도구 호출을 지원하는 모델)
// 책과 다른 점: 규정을 찾는 에이전트에도 검색 도구를 달아 없는 조항을 지어내지 않게 했다
#pragma warning disable MAAI001
using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch21;

internal static class Ex21_04
{
    public static async Task RunAsync()
    {
        IChatClient chat = LocalAi.CreateChatClient();
        var bizTool = new SampleBizTool();

        AIAgent deptAgent = chat.AsAIAgent(name: "DeptExecution",
            description: "부서별 예산 집행 현황을 조회해 표로 돌려준다.",
            instructions: "조회 도구로 부서별 집행액과 집행률을 구한다.",
            tools: [AIFunctionFactory.Create(bizTool.RunSelectAsync)]);
        AIAgent ruleAgent = chat.AsAIAgent(name: "RuleFinder",
            description: "질문과 관련된 회계·예산 규정 조항을 찾아 인용한다.",
            instructions: "규정 검색 결과만 근거로 조항과 출처를 돌려준다.",
            tools: [AIFunctionFactory.Create(FindRegulation)]);

        AIAgent lead = chat.AsHarnessAgent(new HarnessAgentOptions
        {
            Name = "Lead",
            MaxContextWindowTokens = 32_768,
            MaxOutputTokens = 4_096,
            DisableWebSearch = true,
            DisableFileMemory = true,
            BackgroundAgents = [deptAgent, ruleAgent],       // 맡길 수 있는 에이전트
            ChatOptions = new ChatOptions { Instructions =
                "조사는 맡기고, 결과를 모아 정리한다." },
        });

        AgentSession session = await lead.CreateSessionAsync();
        Console.WriteLine(await lead.RunAsync(
            "집행률이 가장 높은 부서를 찾고, 예산을 넘겨 썼다면 관련 규정도 함께 알려 줘.", session));
    }

    [Description("기관 재무 규정에서 관련 조항을 찾는다.")]
    static async Task<string> FindRegulation([Description("찾을 내용")] string query)
    {
        var hits = await new RegulationIndex().SearchAsync(query, top: 3, minScore: 0.2);
        return hits.Count == 0 ? "관련 조항이 없습니다." : string.Join("\n", hits.Select(h => $"[{h.Source}] {h.Text}"));
    }
}
