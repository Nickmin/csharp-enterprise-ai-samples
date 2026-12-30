// 예제 21-7 · 스킬 폴더를 에이전트에 연결하기 (스킬은 예제 21-6: skills/expense-check/SKILL.md)
// 책: 21-05. Agent Skills로 업무 지식 묶기
// 필요: Ollama(도구 호출을 지원하는 모델), 스크립트를 실행할 파이썬
// 스킬 도구는 모두 승인을 받는 것이 기본값이다. 읽기만 하는 두 도구는 바로 쓰게 하고, 스크립트 실행은 콘솔에서 묻는다
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch21;

internal static class Ex21_07
{
    public static async Task RunAsync()
    {
        IChatClient chat = LocalAi.CreateChatClient();

        var skills = new AgentSkillsProvider(
            Path.Combine(AppContext.BaseDirectory, "skills"),   // 스킬 폴더들이 있는 곳
            SubprocessScriptRunner.RunAsync,                   // 스크립트 실행기
            options: new AgentSkillsProviderOptions
            {
                DisableLoadSkillApproval = true,               // 읽기만 하는 두 도구는
                DisableReadSkillResourceApproval = true,       // 승인 없이 바로 쓴다
            });

        AIAgent agent = chat.AsAIAgent(new ChatClientAgentOptions
        {
            Name = "FinanceHelper",
            ChatOptions = new() { Instructions = "재무 업무 도우미. 업무별 스킬을 활용한다." },
            AIContextProviders = [skills],
        });
        Console.WriteLine(await AskWithApprovalAsync(agent,
            "지출결의를 점검해 줘. 음식점, 32만 원, 토요일 밤 11시 40분 사용이야."));
    }

    // 허락을 기다리는 요청이 없어질 때까지 사람에게 묻고, 결정을 에이전트에게 돌려준다(자세한 설명은 23장)
    static async Task<string> AskWithApprovalAsync(AIAgent agent, string question)
    {
        AgentSession session = await agent.CreateSessionAsync();
        var message = new ChatMessage(ChatRole.User, question);
        while (true)
        {
            AgentResponse response = await agent.RunAsync(message, session);
            List<AIContent> decisions = [];
            foreach (AIContent content in response.Messages.SelectMany(m => m.Contents))
            {
                if (content is not ToolApprovalRequestContent request) continue;
                var call = (FunctionCallContent)request.ToolCall;
                Console.WriteLine($"[스크립트 실행 요청] {string.Join(", ", call.Arguments?.Select(a => $"{a.Key}={a.Value}") ?? [])}");
                Console.Write("실행하려면 y> ");
                decisions.Add(request.CreateResponse(approved: Console.ReadLine()?.Trim() is "y" or "Y"));
            }
            if (decisions.Count == 0) return response.Text;
            message = new(ChatRole.User, decisions);
        }
    }
}
