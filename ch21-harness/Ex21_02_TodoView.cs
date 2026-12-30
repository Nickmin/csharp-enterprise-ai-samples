// 예제 21-2 · 에이전트의 할 일 목록을 화면에 보여 주기
// 책: 21-02. 계획 모드와 할 일 관리
// 필요: Ollama(도구 호출을 지원하는 모델)
//
// 실행 결과(예제 21-3, 내용은 모델에 따라 다릅니다)
//   계획: 1) 예산 초과 집행 조회 2) 같은 거래처·같은 날 중복 의심 조회
//         3) 지출결의는 있는데 전표가 없는 건 조회 4) 부서별로 정리해 보고서 작성
//   확인할 점: 점검 기간을 '회계연도 전체'로 할까요, '최근 3개월'로 할까요?
//   □ 예산 초과 집행 조회
//   □ 중복 의심 건 조회
//   □ 전표 미생성 건 조회
//   □ 부서별 점검 보고서 작성
#pragma warning disable MAAI001
using Microsoft.Agents.AI;

namespace BookSamples.Ch21;

internal static class Ex21_02
{
    public static async Task RunAsync()
    {
        AIAgent agent = Ex21_01.CreateAgent();

        AgentSession session = await agent.CreateSessionAsync();
        AgentResponse plan = await agent.RunAsync(
            "연말 결산 전 예산 초과·중복 의심·전표 미생성 점검 계획을 세워 줘.", session);
        Console.WriteLine(plan.Text);                      // 계획과 확인 질문

        TodoProvider? todos = agent.GetService<TodoProvider>();
        if (todos is not null)
        {
            foreach (var item in await todos.GetRemainingTodosAsync(session))
                Console.WriteLine($"□ {item.Title}");
        }

        // 담당자가 화면에서 [계획 승인]을 누르면 실행 모드로
        AgentModeProvider? mode = agent.GetService<AgentModeProvider>();
        if (mode is not null) await mode.SetModeAsync(session, "execute");
        AgentResponse result = await agent.RunAsync("승인합니다. 진행해 주세요.", session);
        Console.WriteLine(result.Text);
    }
}
