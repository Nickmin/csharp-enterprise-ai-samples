// 예제 2-1 · 사내 Ollama 모델에 붙는 첫 에이전트
// 책: 02-01. MAF란 무엇인가
// 필요: Ollama. 주소와 모델은 OLLAMA_ENDPOINT, OLLAMA_MODEL로 바꾼다
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace BookSamples.Ch02;

internal static class Ex02_01
{
    public static async Task RunAsync()
    {
        // 주소와 모델 이름은 코드에 박지 않고 환경 변수에서 읽는다
        var endpoint = Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT")
            ?? throw new InvalidOperationException("OLLAMA_ENDPOINT가 없습니다.");
        var model = Environment.GetEnvironmentVariable("OLLAMA_MODEL") ?? "qwen2.5:7b";

        AIAgent agent = new OllamaApiClient(new Uri(endpoint), model)
            .AsAIAgent(
                instructions: "너는 재무 규정을 쉽게 설명하는 도우미야. 모르면 모른다고 답해.",
                name: "FinanceHelper");

        Console.WriteLine(await agent.RunAsync("법인카드는 어떤 경비에 쓸 수 있나요?"));
    }
}
