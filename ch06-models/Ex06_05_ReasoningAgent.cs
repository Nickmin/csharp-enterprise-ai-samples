// 예제 6-5 · 평소에는 생각을 끄고, 필요한 질문만 깊이 생각하게 하기
// 책: 06-05. 추론 모델과 생각 모드
// 필요: Ollama와 생각 모드가 있는 모델(OLLAMA_THINKING_MODEL, 기본값 qwen3.5:9b)
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch06;

internal static class Ex06_05
{
    public static async Task RunAsync()
    {
        IChatClient chat = LocalAi.CreateChatClient(SampleEnv.Require("OLLAMA_THINKING_MODEL"));

        // ① 평소에는 생각을 끈다. 규정 안내처럼 빨리 답해야 하는 일
        AIAgent agent = chat.AsAIAgent(new ChatClientAgentOptions
        {
            Name = "FinanceHelper",
            ChatOptions = new()
            {
                Instructions = "너는 재무 도우미야. 세 문장 안으로 답해.",
                Reasoning = new() { Effort = ReasoningEffort.None },
            },
        });
        Console.WriteLine(await agent.RunAsync("출장비는 언제까지 정산하나요?"));

        // ② 이번 질문만 깊이 생각하게 한다
        var deep = new ChatClientAgentRunOptions(new ChatOptions
        {
            Reasoning = new() { Effort = ReasoningEffort.High },
        });
        AgentResponse res = await agent.RunAsync(
            "예산은 그대로인데 3월 집행률만 낮아졌어. 가능한 까닭을 따져 줘.", options: deep);

        // ③ 생각한 글은 답과 따로 담겨 온다
        string thought = string.Concat(res.Messages.SelectMany(m => m.Contents)
            .OfType<TextReasoningContent>().Select(t => t.Text));
        Console.WriteLine($"[생각 {thought.Length}자] {thought}");
        Console.WriteLine($"[답] {res.Text}");
    }
}
