// 예제 13-1 · 승인된 예시를 넣어 주는 컨텍스트 공급자
// 책: 13. 사례로 보기 — 재무 AI와 대화·통제
// AI 서버는 필요 없다. 답 대신, 모델이 실제로 받는 지침을 보여 준다
using System.Text;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch13;

public sealed class ApprovedExamplesProvider(IExampleStore store) : AIContextProvider
{
    protected override async ValueTask<AIContext> ProvideAIContextAsync(
        InvokingContext context, CancellationToken ct = default)
    {
        string question =
            AIAgent.CurrentRunContext?.RequestMessages.LastOrDefault()?.Text ?? "";
        // 관리자가 승인한 예시만 찾는다
        var examples = await store.FindApprovedAsync(question, take: 3, ct);
        if (examples.Count == 0) return new AIContext();

        var sb = new StringBuilder("검증된 질문·답 예시다. 형식과 계산을 참고하라.\n");
        foreach (var e in examples)
            sb.AppendLine($"[질문] {e.Question}\n[답] {e.Answer}");
        return new AIContext { Instructions = sb.ToString() };
    }
}

// ── 책에는 이름만 나오는 부분: 승인 예시 저장소 ──
public sealed record ApprovedExample(string Question, string Answer);

public interface IExampleStore
{
    Task<IReadOnlyList<ApprovedExample>> FindApprovedAsync(string question, int take, CancellationToken ct);
}

/// <summary>표 하나를 흉내 낸 저장소. 핵심 낱말이 질문에 들어 있고, 승인된 줄만 돌려준다.</summary>
internal sealed class InMemoryExampleStore : IExampleStore
{
    sealed record Row(string Keyword, bool Approved, ApprovedExample Example);

    static readonly Row[] Rows =
    [
        new("집행률", true, new("홍보부서 집행률은?", "홍보부서의 집행률은 42.0%입니다. (집행 37,800,000원 / 예산 90,000,000원)")),
        new("집행률", false, new("교육부서 집행률은?", "아직 아무도 확인하지 않은 답")),
        new("여비", true, new("여비 정산 기한은?", "복귀한 날부터 14일 이내입니다. (여비 규정(예시) 제15조)")),
    ];

    public Task<IReadOnlyList<ApprovedExample>> FindApprovedAsync(string question, int take, CancellationToken ct)
    {
        IReadOnlyList<ApprovedExample> found =
            [.. Rows.Where(r => r.Approved && question.Contains(r.Keyword)).Take(take).Select(r => r.Example)];
        return Task.FromResult(found);
    }
}

internal static class Ex13_01
{
    public static async Task RunAsync()
    {
        // 모델 앞에 서서, 마지막에 모델로 가는 지침을 찍어 준다
        IChatClient chatClient = new ScriptedChatClient("(가짜 모델의 답)")
            .AsBuilder()
            .Use(getResponseFunc: (messages, options, inner, ct) =>
            {
                Console.WriteLine($"모델이 받은 지침:\n{options?.Instructions}");
                return inner.GetResponseAsync(messages, options, ct);
            }, getStreamingResponseFunc: null)
            .Build();

        AIAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
        {
            ChatOptions = new() { Instructions = "너는 재무 도우미야." },
            AIContextProviders = [new ApprovedExamplesProvider(new InMemoryExampleStore())]
        });
        await agent.RunAsync("연구부서 집행률 알려줘.");
    }
}
