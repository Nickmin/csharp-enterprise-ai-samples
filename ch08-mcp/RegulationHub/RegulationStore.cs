// 예제 8-7의 부품 · 서버가 들고 있는 규정 문서(가상)
using System.Collections.Concurrent;

namespace BookSamples.Ch08.Hub;

/// <summary>예제라서 문서를 메모리에만 둔다. 서버를 끄면 새로 올린 문서는 사라진다. 저장소에 넣는 법은 15장에 있다.</summary>
public static class RegulationStore
{
    sealed record Document(string Title, string Text, string AddedBy);

    static readonly ConcurrentQueue<Document> Documents = new(
    [
        new("여비 규정(예시) 제15조", "출장자는 복귀한 날부터 14일 이내에 증빙을 갖추어 출장 여비를 정산한다.", "처음부터 있던 문서"),
        new("법인카드 사용 규정(예시) 제5조", "법인카드는 심야와 휴일에 쓸 수 없다. 다만 미리 승인을 받은 때에는 그러하지 아니하다.", "처음부터 있던 문서"),
        new("예산 운영 규정(예시) 제9조", "비목 사이의 예산 전용은 예산 담당 부서장의 승인을 받는다.", "처음부터 있던 문서"),
    ]);

    /// <summary>질문에 나온 낱말의 앞 두 글자가 많이 든 문서부터 세 건까지 고르는 아주 단순한 검색.</summary>
    public static string Find(string question)
    {
        string[] keys = [.. question.Split([' ', ',', '?', '.'], StringSplitOptions.RemoveEmptyEntries)
            .Where(word => word.Length >= 2).Select(word => word[..2]).Distinct()];
        string[] found = [.. Documents
            .Select(d => (Document: d, Score: keys.Count(key => $"{d.Title} {d.Text}".Contains(key))))
            .Where(x => x.Score > 0).OrderByDescending(x => x.Score).Take(3)
            .Select(x => $"[{x.Document.Title}] {x.Document.Text}")];
        return found.Length == 0 ? "관련 조항을 찾지 못했습니다." : string.Join("\n", found);
    }

    public static string Add(string title, string text, string addedBy)
    {
        Documents.Enqueue(new(title, text, addedBy));
        return $"‘{title}’ 문서를 올렸습니다. 올린 곳: {addedBy}";
    }
}
