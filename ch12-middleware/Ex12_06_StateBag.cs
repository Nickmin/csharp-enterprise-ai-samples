// 예제 12-6 · 상태 가방에 쓰고, 도구에서 읽기
// 책: 12-05. 공유 상태와 런타임 컨텍스트
// 필요: Ollama(도구 호출을 지원하는 모델)
// 책과 다른 점: 같은 질문을 [DB 조회]를 끄고 한 번, 켜고 한 번 보내 도구의 대답이 달라지는지 본다
using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch12;

internal static class Ex12_06
{
    public static async Task RunAsync()
    {
        AIAgent agent = LocalAi.CreateChatClient().AsAIAgent(
            instructions: "집행률 질문은 반드시 도구로 확인하고, 도구가 돌려준 내용을 그대로 전해.",
            tools: [AIFunctionFactory.Create(GetExecutionRate)]);

        ScreenRequest off = new("홍보부서의 올해 예산 집행률은 얼마야?", "홍보부서", UseDb: false);
        foreach (ScreenRequest request in new[] { off, off with { UseDb = true } })
        {
            AgentSession session = await agent.CreateSessionAsync();

            // 화면 요청을 받는 곳: 이 대화가 DB 조회를 켰는지 적어 둔다
            session.StateBag.SetValue("UseDb", request.UseDb ? "Y" : "N");   // 켬·끔을 글자로
            session.StateBag.SetValue("Department", request.Department);
            AgentResponse answer = await agent.RunAsync(request.Question, session);

            Console.WriteLine($"[DB 조회 {(request.UseDb ? "켬" : "끔")}] {answer.Text}\n");
        }
    }

    // 도구: 실행 중인 세션을 꺼내 상태를 확인한다
    [Description("부서의 올해 예산 집행률을 조회한다.")]
    static async Task<string> GetExecutionRate([Description("부서 정식 명칭")] string dept)
    {
        AgentSession? current = AIAgent.CurrentRunContext?.Session;
        bool useDb = current?.StateBag.GetValue<string>("UseDb") == "Y";
        if (!useDb)
            return "DB 조회가 꺼져 있습니다. 화면에서 [DB 조회]를 켠 뒤 다시 질문해 주세요.";

        return await BizQuery.ExecutionRateAsync(dept);   // 읽기 전용 조회
    }

    // ── 책에는 이름만 나오는 부분 ──

    // 화면에서 온 요청 한 건
    sealed record ScreenRequest(string Question, string Department, bool UseDb);

    // 읽기 전용 조회를 흉내 내어, 가상의 집행 현황 표에서 그 부서의 줄만 고른다
    static class BizQuery
    {
        public static Task<string> ExecutionRateAsync(string dept) => Task.FromResult(
            SampleBizTool.ExecutionTable.Split('\n').FirstOrDefault(line => line.Contains(dept))
            ?? $"{dept}의 자료가 0건입니다.");
    }
}
