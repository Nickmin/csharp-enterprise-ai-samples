// 예제 3-2 · 사내 AI와 외부 AI를 같은 방식으로 다루기
// 책: 03-02. 클라우드 모델과 로컬 모델
// 필요: Ollama, OpenAI 호환 외부 AI(EXTERNAL_AI_ENDPOINT, EXTERNAL_AI_KEY, EXTERNAL_AI_MODEL)
using System.ClientModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;
using OpenAI;

namespace BookSamples.Ch03;

internal static class Ex03_02
{
    static string Env(string name) => SampleEnv.Require(name);   // 값이 없으면 안내하고 멈춘다

    public static async Task RunAsync()
    {
        // 사내 AI: 사내 서버의 Ollama
        IChatClient internalClient =
            new OllamaApiClient(new Uri(Env("INTERNAL_AI_ENDPOINT")), Env("OLLAMA_MODEL"));

        // 외부 AI: OpenAI 호환 게이트웨이 (키는 환경 변수에서만 읽는다)
        IChatClient externalClient = new OpenAIClient(
                new ApiKeyCredential(Env("EXTERNAL_AI_KEY")),
                new OpenAIClientOptions { Endpoint = new Uri(Env("EXTERNAL_AI_ENDPOINT")) })
            .GetChatClient(Env("EXTERNAL_AI_MODEL"))
            .AsIChatClient();

        const string Rules = "너는 재무 업무 도우미야. 근거가 없으면 모른다고 답해.";
        AIAgent internalAgent = internalClient.AsAIAgent(instructions: Rules, name: "Internal");
        AIAgent externalAgent = externalClient.AsAIAgent(instructions: Rules, name: "External");

        // 원칙: DB 정보가 걸린 질문은 사내 AI만
        AIAgent Pick(bool usesDb) => usesDb ? internalAgent : externalAgent;

        foreach (bool usesDb in new[] { true, false })
        {
            AIAgent agent = Pick(usesDb);
            Console.WriteLine($"[DB 사용 {usesDb}] {agent.Name}");
            Console.WriteLine(await agent.RunAsync("예산 전용이 무엇인지 한 문장으로 설명해 줘."));
        }
    }
}
