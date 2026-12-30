// 예제 15-5 · 겹치게 자르기, 조항 단위로 자르기
// 책: 15-03. 사내 문서 적재와 분할
// AI 서버는 필요 없다
using System.Text.RegularExpressions;

namespace BookSamples.Ch15;

internal static class Ex15_05
{
    // ① 고정 크기 + 겹침
    static IEnumerable<string> ChunkBySize(string text, int size = 1200, int overlap = 200)
    {
        for (int start = 0; start < text.Length; start += size - overlap)
        {
            int len = Math.Min(size, text.Length - start);
            yield return text.Substring(start, len);
            if (start + len >= text.Length) yield break;
        }
    }

    // ② 규정은 조항 경계("제12조(…)")로 먼저 나누고, 긴 조항만 다시 자른다
    static IEnumerable<string> ChunkByArticle(string text) =>
        Regex.Split(text, @"(?=제\d+조(?:의\d+)?\s*\()")
             .Where(s => s.Trim().Length > 0)
             .SelectMany(a => a.Length > 1500 ? ChunkBySize(a) : [a]);

    public static Task RunAsync()
    {
        string digits = string.Concat(Enumerable.Range(0, 25).Select(i => $"{i:00}"));   // 50자
        Console.WriteLine($"① 20자씩, 5자 겹치게: {string.Join(" | ", ChunkBySize(digits, size: 20, overlap: 5))}");

        const string regulation =
            "제12조(숙박비) 숙박비는 실비로 지급한다. 제12조의2(특례) 부득이한 때에는 따로 정한다. 제15조(정산) 14일 안에 정산한다.";
        Console.WriteLine("② 조항 단위:");
        foreach (string chunk in ChunkByArticle(regulation))
            Console.WriteLine($"  - {chunk.Trim()}");
        return Task.CompletedTask;
    }
}
