// 예제 15-1 · 임베딩을 만들고 유사도 재 보기
// 책: 15-01. 임베딩 생성하기
// 필요: Ollama의 임베딩 모델(ollama pull bge-m3)
//
// 실행 결과(예제 15-2, 실제 값은 모델과 버전에 따라 다릅니다)
//   차원 수: 1024
//   법인카드를 심야에 사용했다 ↔ 밤늦게 카드로 결제했다 : 0.8xx
//   법인카드를 심야에 사용했다 ↔ 출장 여비를 정산한다 : 0.4xx
using System.Numerics.Tensors;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace BookSamples.Ch15;

internal static class Ex15_01
{
    public static async Task RunAsync()
    {
        string endpoint = SampleEnv.Require("OLLAMA_ENDPOINT");

        IEmbeddingGenerator<string, Embedding<float>> embedder =
            new OllamaApiClient(new Uri(endpoint), SampleEnv.Require("OLLAMA_EMBEDDING_MODEL"));

        string[] sentences =
            ["법인카드를 심야에 사용했다", "밤늦게 카드로 결제했다", "출장 여비를 정산한다"];
        GeneratedEmbeddings<Embedding<float>> vectors = await embedder.GenerateAsync(sentences);

        Console.WriteLine($"차원 수: {vectors[0].Vector.Length}");   // bge-m3는 1024
        for (int i = 1; i < sentences.Length; i++)
        {
            float sim = TensorPrimitives.CosineSimilarity(
                vectors[0].Vector.Span, vectors[i].Vector.Span);
            Console.WriteLine($"{sentences[0]} ↔ {sentences[i]} : {sim:F3}");
        }
    }
}
