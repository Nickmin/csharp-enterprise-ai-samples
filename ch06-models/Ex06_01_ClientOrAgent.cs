// 예제 6-1 · 채팅 클라이언트를 직접 쓰기 vs 에이전트로 쓰기
// 책: 06-01. 채팅 클라이언트와 에이전트 유형
// 필요: Ollama
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch06;

internal static class Ex06_01
{
    public static async Task RunAsync()
    {
        IChatClient client = LocalAi.CreateChatClient();

        // ① 채팅 클라이언트 직접 호출: 한 번 묻고 끝나는 간단한 일
        ChatResponse summary = await client.GetResponseAsync(
            "다음 문장을 20자로 요약해 줘: 출장자는 복귀한 날부터 14일 이내에 증빙을 갖추어 여비를 정산한다.");
        Console.WriteLine(summary.Text);

        // ② 같은 클라이언트를 에이전트로: 지침·도구·세션이 필요한 일
        AIAgent agent = client.AsAIAgent(
            instructions: "너는 재무 도우미야.", name: "FinanceHelper");
        Console.WriteLine(await agent.RunAsync("예산 전용이 뭐예요?"));
    }
}
