using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace BookSamples;

/// <summary>
/// 책의 여러 예제가 "이미 있다"고 보고 쓰는 chatClient·agent를 만들어 준다.
/// 주소와 모델은 OLLAMA_ENDPOINT, OLLAMA_MODEL에서 읽는다.
/// </summary>
public static class LocalAi
{
    public static OllamaApiClient CreateClient(string? model = null) => new(
        new HttpClient
        {
            BaseAddress = new Uri(SampleEnv.Require("OLLAMA_ENDPOINT")),
            Timeout = TimeSpan.FromMinutes(10),   // CPU로 돌리면 첫 답이 늦다. 기본값(100초)은 짧다
        },
        model ?? SampleEnv.Require("OLLAMA_MODEL"));

    public static IChatClient CreateChatClient(string? model = null) => CreateClient(model);

    public static IEmbeddingGenerator<string, Embedding<float>> CreateEmbedder() =>
        CreateClient(SampleEnv.Require("OLLAMA_EMBEDDING_MODEL"));

    /// <summary>5장에서 만든 재무 도우미와 같은 역할의 에이전트.</summary>
    public static AIAgent CreateFinanceHelper() => CreateChatClient().AsAIAgent(
        instructions: "너는 재무 절차를 쉬운 말로 설명하는 도우미야. 근거가 없으면 모른다고 답해. 다섯 줄 이내로 답해.",
        name: "FinanceHelper");
}
