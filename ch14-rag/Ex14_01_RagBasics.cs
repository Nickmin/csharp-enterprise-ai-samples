// 예제 14-1 · RAG의 뼈대 — 찾고, 붙이고, 묻는다(개념 코드)
// 책: 14-01. RAG의 개념과 기업 적용
// 필요: Ollama. 검색 대상은 예제용 가상 규정(common/SampleRegulations.cs)
using Microsoft.Agents.AI;

namespace BookSamples.Ch14;

internal static class Ex14_01
{
    public static async Task RunAsync()
    {
        var regulationIndex = new RegulationIndex();
        AIAgent agent = LocalAi.CreateFinanceHelper();
        string question = "법인카드를 밤 11시 30분에 썼는데 규정에 어긋나나요?";

        // ① 찾는다: 질문과 관련된 규정 조각 6개
        var chunks = await regulationIndex.SearchAsync(question, top: 6);

        // ② 붙인다: 조각마다 출처를 달아 하나의 근거 묶음으로
        string context = string.Join("\n\n", chunks.Select(c => $"[{c.Source}] {c.Text}"));

        // ③ 묻는다: 근거 안에서만 답하라고 지시한다
        var answer = await agent.RunAsync(
            $"아래 근거 안에서만 답하고 출처를 밝혀라.\n\n[근거]\n{context}\n\n[질문]\n{question}");

        Console.WriteLine($"찾은 조각:\n{context}\n\n답: {answer.Text}");
    }
}
