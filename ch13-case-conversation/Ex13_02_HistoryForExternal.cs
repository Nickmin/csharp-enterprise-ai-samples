// 예제 13-2 · 외부 AI에 넘길 이전 대화 고르기
// 책: 13. 사례로 보기 — 재무 AI와 대화·통제
// AI 서버는 필요 없다
using System.Text.RegularExpressions;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch13;

internal static class Ex13_02
{
    // DB를 끄고 나눈 대화(UseDb == false)만 외부 AI에 넘긴다.
    // 켜고 나눈 대화(true)와 켰는지 모르는 옛 대화(null)는 모두 제외한다.
    static IReadOnlyList<ChatMessage> HistoryForExternal(IEnumerable<StoredMessage> history)
    {
        var allowed = history.Where(m => m.UseDb == false).ToList();
        Log.Information("[DB 보호] 외부 AI에 이전 대화 {Allowed}/{Total}건",
                        allowed.Count, history.Count());
        return allowed.Select(m => m.ToChatMessage()).ToList();
    }

    public static Task RunAsync()
    {
        StoredMessage[] history =
        [
            new(ChatRole.User, "언제 나눈 대화인지 모르는 옛 질문", UseDb: null),
            new(ChatRole.User, "홍보부서 집행액 조회해 줘.", UseDb: true),
            new(ChatRole.Assistant, "집행액은 37,800,000원입니다.", UseDb: true),
            new(ChatRole.User, "출장 여비 정산 절차 알려줘.", UseDb: false),
            new(ChatRole.Assistant, "복귀 후 14일 안에 증빙을 갖추어 정산합니다.", UseDb: false),
        ];
        foreach (ChatMessage m in HistoryForExternal(history))
            Console.WriteLine($"  {m.Role}: {m.Text}");
        return Task.CompletedTask;
    }

    // ── 책에는 이름만 나오는 부분 ──

    // 저장해 둔 대화 한 줄. UseDb는 그때 [DB 조회]를 켰는지이고, 모르면 null
    sealed record StoredMessage(ChatRole Role, string Text, bool? UseDb)
    {
        public ChatMessage ToChatMessage() => new(Role, Text);
    }

    // 로그 라이브러리 대신, 중괄호 자리에 값을 차례로 넣어 화면에 찍는다
    static class Log
    {
        public static void Information(string template, params object[] values)
        {
            int next = 0;
            Console.WriteLine(Regex.Replace(template, @"\{\w+\}", _ => $"{values[next++]}"));
        }
    }
}
