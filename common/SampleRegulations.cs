namespace BookSamples;

/// <summary>검색 결과 하나.</summary>
public sealed record RegulationHit(string DocumentId, string DocumentTitle, string Article, string Text, double Score)
{
    public string Source => $"{DocumentTitle} {Article}";
}

/// <summary>
/// 예제용 가상 규정 모음. 실제 기관의 규정이 아니다.
/// 검색은 두 글자 조각이 얼마나 겹치는지로 점수를 매기는 단순한 방식이다(임베딩 검색은 15장).
/// </summary>
public sealed class RegulationIndex
{
    static readonly (string Id, string Title, string Article, string Text)[] Articles =
    [
        ("travel-012", "여비 규정(예시)", "제12조(숙박비)", "숙박비는 실비로 지급하되, 1일 상한액은 별표 2에 따른다."),
        ("travel-015", "여비 규정(예시)", "제15조(정산)", "출장자는 복귀한 날부터 14일 이내에 교통비와 숙박비 증빙을 갖추어 출장 여비를 정산한다."),
        ("card-005", "법인카드 사용 규정(예시)", "제5조(사용 제한)", "법인카드는 심야(23:00~06:00)와 휴일에 쓸 수 없다. 다만 사유를 적어 미리 승인을 받은 때에는 그러하지 아니하다."),
        ("card-007", "법인카드 사용 규정(예시)", "제7조(한도)", "음식점에서 쓰는 법인카드는 1회 30만 원을 넘을 수 없다."),
        ("promo-004", "업무추진비 집행 지침(예시)", "제4조(간담회)", "직원 간담회 식비는 업무추진비로 집행할 수 있다. 이때 참석자 명단과 목적을 함께 남긴다."),
        ("promo-006", "업무추진비 집행 지침(예시)", "제6조(집행 제한)", "업무추진비로 개인 선물이나 직원 생일 선물을 살 수 없다."),
        ("budget-009", "예산 운영 규정(예시)", "제9조(전용)", "같은 사업 안에서 비목 사이의 예산 전용은 예산 담당 부서장의 승인을 받는다."),
        ("budget-011", "예산 운영 규정(예시)", "제11조(이월)", "계약을 맺었으나 연도 안에 지출하지 못한 예산은 이사회 승인을 받아 다음 연도로 이월할 수 있다."),
    ];

    public Task<IReadOnlyList<RegulationHit>> SearchAsync(
        string query, int top = 6, double minScore = 0.0, CancellationToken ct = default)
    {
        HashSet<string> q = Pairs(query);
        IReadOnlyList<RegulationHit> hits = Articles
            .Select(a => new RegulationHit(a.Id, a.Title, a.Article, a.Text,
                Overlap(q, Pairs($"{a.Title}{a.Article}{a.Text}"))))
            .Where(h => h.Score > minScore)
            .OrderByDescending(h => h.Score)
            .Take(top)
            .ToList();
        return Task.FromResult(hits);
    }

    /// <summary>이름에 이 낱말이 든 조항을 모두 이어 붙여 돌려준다.</summary>
    public string Get(string keyword) => string.Join("\n", Articles
        .Where(a => $"{a.Article}{a.Text}".Contains(keyword.Split(' ')[^1], StringComparison.Ordinal))
        .Select(a => $"[{a.Title} {a.Article}] {a.Text}"));

    // 질문의 두 글자 조각 가운데 조항에도 있는 것의 비율
    static double Overlap(HashSet<string> q, HashSet<string> d) =>
        q.Count == 0 ? 0 : (double)q.Count(d.Contains) / q.Count;

    // 글자와 숫자만 남기고 두 글자씩 겹쳐 자른다. "숙박비" → 숙박, 박비
    static HashSet<string> Pairs(string text)
    {
        string letters = string.Concat(text.Where(char.IsLetterOrDigit));
        return letters.Zip(letters.Skip(1), (left, right) => $"{left}{right}").ToHashSet();
    }
}
