// 예제 12-1 · 미들웨어를 끼우는 두 자리
// 책: 12-01. 에이전트 파이프라인 구조
// 필요: Ollama(도구 호출을 지원하는 모델)
// 질문에 주민등록번호 모양의 가짜 글자를 넣어, 모델에 가기 전에 가려지는지도 본다
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using static BookSamples.Ch12.Middlewares;

namespace BookSamples.Ch12;

internal static class Ex12_01
{
    public static async Task RunAsync()
    {
        IChatClient chatClient = LocalAi.CreateChatClient();
        AIFunction sqlTool = AIFunctionFactory.Create(new SampleBizTool().RunSelectAsync);

        // ① 채팅 클라이언트에 끼운다 — 모델 호출마다 실행
        IChatClient timedClient = chatClient
            .AsBuilder()
            .Use(getResponseFunc: TimeModelCall, getStreamingResponseFunc: null)
            .Build();

        // ② 에이전트에 끼운다 — 함수 호출 미들웨어와 에이전트 실행 미들웨어
        AIAgent guarded = timedClient
            .AsAIAgent(instructions: "너는 재무 도우미야.", tools: [sqlTool])
            .AsBuilder()
            .Use(AuditFunctionCall)        // 함수 호출 미들웨어
            .Use(MaskPersonalInfo, null)   // 에이전트 실행 미들웨어(스트리밍은 null)
            .Build();

        Console.WriteLine(await guarded.RunAsync(
            "제 번호는 000000-0000000이에요. 도구로 부서별 예산 집행률을 조회해서 알려 주세요."));
    }
}
