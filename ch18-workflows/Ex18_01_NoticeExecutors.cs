// 예제 18-1 · 세 실행기 — 읽기, 추출, 점검
// 책: 18-01. 워크플로의 구성 요소 — 실행기와 에지
// 실행은 예제 18-2가 맡는다
using Microsoft.Agents.AI.Workflows;

namespace BookSamples.Ch18;

public sealed record NoticeDoc(string FileName, string Text);
public sealed record NoticeItems(string FileName, Dictionary<string, string> Values);

// ① 파일 경로를 받아 글자를 읽는다
internal sealed class ReadExecutor() : Executor<string, NoticeDoc>("Read")
{
    public override async ValueTask<NoticeDoc> HandleAsync(
        string path, IWorkflowContext context, CancellationToken ct = default)
    {
        string text = await File.ReadAllTextAsync(path, ct);
        return new NoticeDoc(Path.GetFileName(path), text);   // 반환값이 다음 메시지
    }
}

// ② '라벨 : 값' 줄을 찾아 항목으로 만든다
internal sealed class ExtractExecutor() : Executor<NoticeDoc, NoticeItems>("Extract")
{
    public override ValueTask<NoticeItems> HandleAsync(
        NoticeDoc doc, IWorkflowContext context, CancellationToken ct = default)
    {
        var values = new Dictionary<string, string>();
        foreach (string line in doc.Text.Split('\n'))
        {
            int i = line.IndexOf(':');
            if (i > 0) values[line[..i].Trim()] = line[(i + 1)..].Trim();
        }
        return ValueTask.FromResult(new NoticeItems(doc.FileName, values));
    }
}

// ③ 필수 항목을 점검하고, 결과를 워크플로 출력으로 내보낸다
[YieldsOutput(typeof(string))]                       // 글자(string)를 내보낸다는 표시(없으면 실행할 때 오류가 난다)
internal sealed class CheckExecutor() : Executor<NoticeItems>("Check")
{
    static readonly string[] Required = ["공고명", "입찰마감일시", "추정가격"];

    public override async ValueTask HandleAsync(
        NoticeItems items, IWorkflowContext context, CancellationToken ct = default)
    {
        var missing = Required.Where(k => !items.Values.ContainsKey(k)).ToList();
        string report = missing.Count == 0
            ? $"{items.FileName}: 필수 항목 모두 있음"
            : $"{items.FileName}: 누락 — {string.Join(", ", missing)}";
        await context.YieldOutputAsync(report, ct);
    }
}
