// 예제 15-3 · 규정 조각 저장하고 의미로 찾기
// 책: 15-02. 벡터 저장소 추상화 — Microsoft.Extensions.VectorData
// 필요: Ollama의 임베딩 모델(bge-m3)
using CommunityToolkit.VectorData.InMemory;
using Microsoft.Extensions.VectorData;

namespace BookSamples.Ch15;

internal static class Ex15_03
{
    public static async Task RunAsync()
    {
        var embedder = LocalAi.CreateEmbedder();

        VectorStore store = new InMemoryVectorStore(new() { EmbeddingGenerator = embedder });
        VectorStoreCollection<string, RegulationChunk> chunks =
            store.GetCollection<string, RegulationChunk>("regulations");
        await chunks.EnsureCollectionExistsAsync();

        await chunks.UpsertAsync(new RegulationChunk
        {
            Id = "travel-012-1", Title = "여비 규정", Article = "제12조(숙박비)",
            Text = "숙박비는 실비로 지급하되, 1일 상한액은 별표 2에 따른다."   // 예시 문장
        });
        await chunks.UpsertAsync(new RegulationChunk
        {
            Id = "budget-009-1", Title = "예산 운영 규정", Article = "제9조(전용)",
            Text = "비목 사이의 예산 전용은 예산 담당 부서장의 승인을 받는다."   // 예시 문장
        });

        await foreach (var hit in chunks.SearchAsync("호텔비는 하루 얼마까지?", 3))
            Console.WriteLine($"{hit.Score:F3}  {hit.Record.Title} {hit.Record.Article}");
    }
}

public sealed class RegulationChunk
{
    [VectorStoreKey] public string Id { get; set; } = "";
    [VectorStoreData] public string Title { get; set; } = "";
    [VectorStoreData] public string Article { get; set; } = "";
    [VectorStoreData] public string Text { get; set; } = "";

    [VectorStoreVector(dimensions: 1024)]            // bge-m3의 차원 수
    public string Embedding => Text;                 // 저장할 때 자동으로 임베딩된다
}
