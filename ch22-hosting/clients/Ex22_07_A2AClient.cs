// 예제 22-7 · 다른 부서의 A2A 에이전트 부르기
// 책: 22-05. A2A로 에이전트 연결하기
// 필요: A2A로 공개된 에이전트의 주소(CONTRACT_AGENT_HOST)
// 책과 다른 점: https가 아닌 주소는 거절되므로, 내 PC(localhost)에서 시험할 때만 http를 허용한다
#pragma warning disable MAAI001   // http 허용 선택지는 실험 단계
using A2A;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.A2A;

namespace BookSamples.Ch22.Clients;

internal static class Ex22_07
{
    public static async Task RunAsync()
    {
        var host = new Uri(SampleEnv.Require("CONTRACT_AGENT_HOST"));
        A2ACardResolver resolver = new(host);
        // 소개장(에이전트 카드)에 적힌 주소가 우리가 허용한 곳이 아니면 연결하지 않는다
        AIAgent contractAgent = await resolver.GetAIAgentAsync([host.Host],
            new A2AAgentOptions() { AllowAgentCardHostsInsecureHttp = host.IsLoopback });

        AgentResponse res =
            await contractAgent.RunAsync("2026년 진행 중인 용역 계약 목록을 알려 줘.");
        Console.WriteLine(res.Text);
    }
}
