// 예제 3-3 · 서버에서 강제하는 외부 전송 규칙(개념 코드)
// 책: 03-03. 신뢰 경계와 보안 원칙
// AI 서버는 필요 없다
namespace BookSamples.Ch03;

public enum AiTarget { Internal, External, Compare }

public static class OutboundPolicy
{
    // ① 화면이 무엇을 요청했든, DB 조회가 켜진 대화는 사내 AI로 고정한다
    public static AiTarget Decide(bool useDb, AiTarget requested)
        => useDb ? AiTarget.Internal : requested;

    // ② 외부로 보낼 자료는 허용 목록에 있는 종류만 담는다
    static readonly HashSet<string> Allowed = ["UserQuestion", "Regulation"];

    public static IEnumerable<Material> ForExternal(IEnumerable<Material> items)
        => items.Where(m => Allowed.Contains(m.Kind));
}

public record Material(string Kind, string Text);

internal static class Ex03_03
{
    public static Task RunAsync()
    {
        Console.WriteLine($"DB 켬 + 외부 요청 → {OutboundPolicy.Decide(true, AiTarget.External)}");
        Console.WriteLine($"DB 끔 + 외부 요청 → {OutboundPolicy.Decide(false, AiTarget.External)}");

        Material[] items =
        [
            new("UserQuestion", "출장 여비 정산 절차 알려줘"),
            new("Regulation", "여비 규정(예시) 제15조"),
            new("QueryResult", "부서별 집행액 표"),       // 목록에 없으니 나가지 않는다
            new("Unknown", "출처를 모르는 글"),
        ];
        Console.WriteLine($"외부로 나가는 자료: {string.Join(", ", OutboundPolicy.ForExternal(items).Select(m => m.Kind))}");
        return Task.CompletedTask;
    }
}
