// 예제 9-1 · 사내·외부·동시비교를 MAF로 옮긴다면
// 책: 09. 사례로 보기 — 재무 AI와 에이전트·도구
// 필요: Ollama. 외부 AI 값(EXTERNAL_AI_*)이 없으면 외부 AI 자리에도 사내 AI를 넣어 흐름만 본다
using System.ClientModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace BookSamples.Ch09;

public enum AiChoice { Internal, External, Compare }

public sealed class AgentResolver(AIAgent internalAgent, AIAgent externalAgent)
{
    public async Task<IReadOnlyList<(string Who, string Text)>> AskAsync(
        string question, AiChoice choice, bool useDb, CancellationToken ct = default)
    {
        if (useDb) choice = AiChoice.Internal;   // 원칙: DB 조회는 사내 AI만

        if (choice != AiChoice.Compare)
        {
            AIAgent agent = choice == AiChoice.Internal ? internalAgent : externalAgent;
            AgentResponse r = await agent.RunAsync(question, cancellationToken: ct);
            return [(agent.Name ?? "AI", r.Text)];
        }

        // 동시비교: 둘을 동시에 부르고, 한쪽이 실패해도 다른 쪽 답은 보여 준다
        Task<AgentResponse> a = internalAgent.RunAsync(question, cancellationToken: ct);
        Task<AgentResponse> b = externalAgent.RunAsync(question, cancellationToken: ct);
        await Task.WhenAll(a.ContinueWith(_ => { }), b.ContinueWith(_ => { }));

        return [("사내 AI", a.IsCompletedSuccessfully ? a.Result.Text : "(응답 실패)"),
                ("외부 AI", b.IsCompletedSuccessfully ? b.Result.Text : "(응답 실패)")];
    }
}

internal static class Ex09_01
{
    public static async Task RunAsync()
    {
        const string Rules = "너는 재무 업무 도우미야. 한 문장으로 답해.";
        AIAgent internalAgent = LocalAi.CreateChatClient().AsAIAgent(instructions: Rules, name: "사내 AI");
        AIAgent externalAgent = CreateExternalClient().AsAIAgent(instructions: Rules, name: "외부 AI");
        var resolver = new AgentResolver(internalAgent, externalAgent);

        foreach (var (choice, useDb) in new[] { (AiChoice.External, true), (AiChoice.Compare, false) })
        {
            Console.WriteLine($"[요청 {choice}, DB 조회 {useDb}]");
            foreach (var (who, text) in await resolver.AskAsync("예산 이월이 뭐예요?", choice, useDb))
                Console.WriteLine($"{who}: {text}");
        }
    }

    static IChatClient CreateExternalClient() => SampleEnv.Get("EXTERNAL_AI_KEY") is not string key
        ? LocalAi.CreateChatClient()
        : new OpenAIClient(new ApiKeyCredential(key),
                new OpenAIClientOptions { Endpoint = new Uri(SampleEnv.Require("EXTERNAL_AI_ENDPOINT")) })
            .GetChatClient(SampleEnv.Require("EXTERNAL_AI_MODEL"))
            .AsIChatClient();
}
