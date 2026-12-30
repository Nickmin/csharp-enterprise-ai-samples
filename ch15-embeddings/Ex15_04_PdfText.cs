// 예제 15-4 · PDF에서 글자 뽑기
// 책: 15-03. 사내 문서 적재와 분할
// AI 서버는 필요 없다. 예제용으로 만든 가상 규정 PDF(data/여비규정.pdf)를 읽는다
using UglyToad.PdfPig;

namespace BookSamples.Ch15;

internal static class Ex15_04
{
    public static Task RunAsync()
    {
        using PdfDocument pdf = PdfDocument.Open("data/여비규정.pdf");
        string text = string.Join("\n", pdf.GetPages().Select(p => p.Text));
        Console.WriteLine($"{pdf.NumberOfPages}쪽, {text.Length:N0}자");
        Console.WriteLine(text);
        return Task.CompletedTask;
    }
}
