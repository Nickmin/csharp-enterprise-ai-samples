// 예제 21-5 · 세 가지 평가기로 반복하기
// 책: 21-04. 반복으로 결과 다듬기
// ①은 AI 서버 없이 가짜 모델로 돌려 본다. ②와 ③은 Ollama(도구 호출을 지원하는 모델)가 필요하다
#pragma warning disable MAAI001
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch21;

internal static class Ex21_05
{
    static AIAgent ByMarker(AIAgent agent)
    {
        // ① 완료 표식: 답에 표식이 나올 때까지
        AIAgent byMarker = new LoopAgent(agent,
            new CompletionMarkerLoopEvaluator("<완료>"),
            new LoopAgentOptions { MaxIterations = 5 });
        return byMarker;
    }

    static AIAgent ByTodos(AIAgent agent)
    {
        // ② 조건 함수: 남은 할 일이 없을 때까지
        AIAgent byTodos = new LoopAgent(agent,
            new DelegateLoopEvaluator(async (ctx, ct) =>
            {
                var todos = ctx.Agent.GetService<TodoProvider>()!;
                var left = await todos.GetRemainingTodosAsync(ctx.Session, ct);
                return left.Count > 0
                    ? LoopEvaluation.Continue($"남은 할 일 {left.Count}개를 마저 처리하세요.")
                    : LoopEvaluation.Stop();
            }),
            new LoopAgentOptions { MaxIterations = 6 });
        return byTodos;
    }

    static AIAgent ByJudge(AIAgent agent, IChatClient judgeChatClient)
    {
        // ③ AI 심사: 다른 모델이 '충분한가?'를 판정
        AIAgent byJudge = new LoopAgent(agent,
            new AIJudgeLoopEvaluator(judgeChatClient),
            new LoopAgentOptions { MaxIterations = 4 });
        return byJudge;
    }

    public static async Task RunAsync()
    {
        AIAgent scripted = new ScriptedChatClient("초안입니다.", "고친 초안입니다.", "최종본입니다. <완료>")
            .AsAIAgent(name: "Drafter");
        AgentResponse drafts = await ByMarker(scripted).RunAsync("보고서를 써 줘. 끝나면 <완료>라고 적어.");
        Console.WriteLine("① 완료 표식:");
        foreach (ChatMessage m in drafts.Messages.Where(m => m.Role == ChatRole.Assistant))
            Console.WriteLine($"  - {m.Text}");

        AIAgent harness = Ex21_01.CreateAgent();
        Console.WriteLine($"② 할 일이 없을 때까지: {await ByTodos(harness).RunAsync("부서별 집행률을 점검할 일 두 가지를 정하고 처리해 줘.")}");

        IChatClient chat = LocalAi.CreateChatClient();
        AIAgent writer = chat.AsAIAgent(instructions: "두 문장으로 답한다.", name: "Writer");
        Console.WriteLine($"③ AI 심사: {await ByJudge(writer, chat).RunAsync("예산 이월과 전용의 차이를 설명해 줘.")}");
    }
}
