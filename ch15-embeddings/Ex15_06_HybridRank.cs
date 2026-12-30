// 예제 15-6 · 두 검색 결과를 순위로 합치기 — RRF
// 책: 15-04. 벡터 저장소 선택하기
// AI 서버는 필요 없다
namespace BookSamples.Ch15;

internal static class Ex15_06
{
    // bm25Ids, vectorIds: 각 검색의 결과 조각 ID를 순위대로 담은 목록
    static List<(string Id, double Score)> Fuse(IList<string> bm25Ids, IList<string> vectorIds,
                                               int k = 60)
    {
        var score = new Dictionary<string, double>();
        void Add(IList<string> ids)
        {
            for (int rank = 0; rank < ids.Count; rank++)
                score[ids[rank]] = score.GetValueOrDefault(ids[rank]) + 1.0 / (k + rank + 1);
        }
        Add(bm25Ids);
        Add(vectorIds);
        return score.OrderByDescending(p => p.Value).Select(p => (p.Key, p.Value)).ToList();
    }

    public static Task RunAsync()
    {
        string[] bm25 = ["card-005", "card-007", "travel-012"];
        string[] vector = ["card-007", "promo-004", "card-005"];
        foreach (var (id, score) in Fuse(bm25, vector))
            Console.WriteLine($"{score:F5}  {id}");
        return Task.CompletedTask;
    }
}
