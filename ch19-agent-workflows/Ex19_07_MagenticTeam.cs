// 예제 19-7 · Magentic 팀 구성
// 책: 19-03. 핸드오프·그룹 채팅·Magentic 오케스트레이션
// 필요: Ollama. 관리자가 여러 번 계획을 세우므로 작은 모델로는 오래 걸리거나 끝내지 못할 수 있다
// 관리자는 계획을 세우면 사람의 승인을 기다린다(기본값). 콘솔에서 승인하거나 고칠 점을 적는다.
// 승인 없이 바로 진행하려면 .RequirePlanSignoff(false)를 붙인다
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.AI.Workflows.Specialized.Magentic;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch19;

internal static class Ex19_07
{
    public static async Task RunAsync()
    {
        IChatClient chat = LocalAi.CreateChatClient();
        AIAgent manager = chat.AsAIAgent(name: "Manager", instructions: "팀을 지휘해 과제를 끝낸다.");
        AIAgent researcher = chat.AsAIAgent(name: "Researcher", instructions: "주어진 자료에서 사실만 뽑는다.", description: "자료 조사");
        AIAgent analyst = chat.AsAIAgent(name: "Analyst", instructions: "뽑은 사실을 비교하고 특이점을 찾는다.", description: "분석");
        AIAgent writer = chat.AsAIAgent(name: "Writer", instructions: "분석 결과를 세 줄 보고서로 쓴다.", description: "보고서 작성");

        Workflow team = new MagenticWorkflowBuilder(manager)   // 관리자 에이전트
            .AddParticipants([researcher, analyst, writer])
            .WithName("연말 집행 분석팀")
            .WithDescription("자료 조사 → 분석 → 보고서 작성을 관리자가 지휘")
            .WithMaxRounds(5)                                  // 끝없이 돌지 않게 회차 상한
            .Build();

        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(
            team, new ChatMessage(ChatRole.User, File.ReadAllText("data/집행자료.md")));
        await run.TrySendMessageAsync(new TurnToken(emitEvents: true));   // 출발 신호

        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            if (evt is MagenticPlanCreatedEvent or MagenticReplannedEvent)
                Console.WriteLine($"[계획] {evt.Data}");
            else if (evt is RequestInfoEvent info              // 계획을 승인해 달라는 요청
                     && info.Request.TryGetDataAs<MagenticPlanReviewRequest>(out var review))
            {
                Console.Write("이 계획대로 하려면 Enter, 고칠 점이 있으면 적어 주세요> ");
                string? change = Console.ReadLine();
                MagenticPlanReviewResponse reply = string.IsNullOrWhiteSpace(change)
                    ? review.Approve() : review.Revise(change);
                await run.SendResponseAsync(info.Request.CreateResponse(reply));
            }
            else if (evt is AgentResponseUpdateEvent update)   // 팀원의 글 조각
                Console.Write(update.Update.Text);
            else if (evt is WorkflowOutputEvent output         // 관리자의 마지막 답
                     && output.Is<List<ChatMessage>>(out var answer))
                Console.WriteLine($"\n[마지막 답] {answer[^1].Text}");
            else if (evt is WorkflowErrorEvent { Exception: { } error })
                throw error;
        }
        Console.WriteLine();
    }
}
