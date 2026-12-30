// 예제 10-1 · 세션으로 대화 이어 가기, 저장했다가 다시 열기
// 책: 10-01. 에이전트 세션으로 다중 회차 대화하기
// 필요: Ollama
// session.json에는 나눈 말이 그대로 담긴다. 저장소에 올라가지 않도록 .gitignore에 적어 두었다
using System.Text.Json;
using Microsoft.Agents.AI;

namespace BookSamples.Ch10;

internal static class Ex10_01
{
    public static async Task RunAsync()
    {
        AIAgent agent = LocalAi.CreateFinanceHelper();

        AgentSession session = await agent.CreateSessionAsync();
        Console.WriteLine(await agent.RunAsync("제 부서는 홍보부서예요.", session));
        Console.WriteLine(await agent.RunAsync("우리 부서가 연말에 챙길 결산 업무는요?", session));

        // 세션을 JSON으로 바꿔 저장해 둔다 (파일, DB, 캐시 어디든)
        JsonElement saved = await agent.SerializeSessionAsync(session);
        await File.WriteAllTextAsync("session.json", saved.GetRawText());

        // 나중에 다시 읽어 와서 이어 간다
        using JsonDocument doc = JsonDocument.Parse(await File.ReadAllTextAsync("session.json"));
        AgentSession resumed = await agent.DeserializeSessionAsync(doc.RootElement);
        Console.WriteLine(await agent.RunAsync("방금 말한 첫째 업무를 더 자세히요.", resumed));
    }
}
