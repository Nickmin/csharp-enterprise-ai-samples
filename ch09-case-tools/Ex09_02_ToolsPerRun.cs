// 예제 9-2 · [DB 조회]를 켰을 때만 조회 도구를 주기
// 책: 09. 사례로 보기 — 재무 AI와 에이전트·도구
// 필요: Ollama(도구 호출을 지원하는 모델). DB 대신 가상의 조회 도구(common/SampleBiz.cs)를 쓴다
// 책과 다른 점: 같은 질문을 [DB 조회]를 끄고 한 번, 켜고 한 번 물어 답이 어떻게 달라지는지 본다
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch09;

internal static class Ex09_02
{
    public static async Task RunAsync()
    {
        const string question = "올해 부서별 예산 집행률을 알려줘.";
        var bizQuery = new SampleBizTool();
        AIAgent internalAgent = LocalAi.CreateChatClient().AsAIAgent(
            name: "Internal",
            instructions: "너는 재무 업무 도우미야. 조회 도구가 있으면 도구로 확인한 값만 말하고, 도구가 없으면 조회할 수 없다고 답해.");

        // 에이전트는 도구 없이 만들어 두고, 실행할 때 필요한 도구만 건넨다
        // SELECT 전용 조회 도구
        AIFunction dbTool = AIFunctionFactory.Create(bizQuery.RunSelectAsync);

        foreach (bool useDb in new[] { false, true })
        {
            AgentSession session = await internalAgent.CreateSessionAsync();

            var runOptions = new ChatClientAgentRunOptions(new ChatOptions
            {
                Tools = useDb ? [dbTool] : []    // 체크하지 않으면 DB 도구 자체가 없다
            });

            AgentResponse answer = await internalAgent.RunAsync(question, session, runOptions);
            Console.WriteLine($"[DB 조회 {(useDb ? "켬" : "끔")}] {answer.Text}\n");
        }
    }
}
