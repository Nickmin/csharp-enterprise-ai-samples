// 예제 7-4 · 총괄 에이전트가 전문 에이전트를 부른다
// 책: 07-04. 다른 에이전트를 도구로 쓰기
// 필요: Ollama(도구 호출을 지원하는 모델)
using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch07;

internal static class Ex07_04
{
    public static async Task RunAsync()
    {
        IChatClient chatClient = LocalAi.CreateChatClient();

        AIAgent ruleAgent = chatClient.AsAIAgent(
            name: "RuleAgent",
            description: "기관 재무 규정을 찾아 조항 번호와 함께 해석하는 에이전트",
            instructions: "규정 근거를 조항 번호와 함께 답한다. 근거가 없으면 없다고 답한다.",
            tools: [AIFunctionFactory.Create(RegulationSearch.Find)]);

        AIAgent reportAgent = chatClient.AsAIAgent(
            name: "ReportAgent",
            description: "주어진 사실을 보고서 문장으로 다듬는 에이전트",
            instructions: "주어진 사실만 써서 세 문장 이내의 보고서 문장으로 정리한다.");

        AIAgent lead = chatClient.AsAIAgent(
            name: "LeadAgent",
            instructions: "질문을 나눠 필요한 에이전트에게 맡기고, 결과를 합쳐 답한다.",
            tools: [ruleAgent.AsAIFunction(), reportAgent.AsAIFunction()]);

        Console.WriteLine(await lead.RunAsync(
            "업무추진비로 직원 간담회 식비를 써도 되는지 규정을 찾고, " +
            "결재 문서에 넣을 문장으로 정리해 줘."));
    }
}

// 책에는 이름만 나오는 규정 검색 도구. 예제용 가상 규정에서 찾는다
internal static class RegulationSearch
{
    static readonly RegulationIndex Index = new();

    [Description("기관 재무 규정에서 질문과 관련된 조항을 찾는다.")]
    public static async Task<string> Find([Description("찾을 내용")] string query)
    {
        Console.WriteLine($"  [도구] 규정 검색: {query}");
        IReadOnlyList<RegulationHit> hits = await Index.SearchAsync(query, top: 3, minScore: 0.2);
        return hits.Count == 0
            ? "관련 조항을 찾지 못했습니다."
            : string.Join("\n", hits.Select(h => $"[{h.Source}] {h.Text}"));
    }
}
