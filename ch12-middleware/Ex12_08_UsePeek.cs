// 예제 12-8 · 엿보기를 끼우고 질문하기
// 책: 12-06. 모델에 보낸 내용 그대로 보기
// 필요: Ollama(도구 호출을 지원하는 모델)
//
// 실행 결과(예제 12-9, 마지막 줄의 답은 모델에 따라 다릅니다)
//   ── 모델 호출 1 ──
//   지침 | 너는 재무 도우미야. 시각 판정은 도구로 해.
//   도구 | IsLateNight
//   user | 법인카드를 23시 30분에 썼어. 심야 사용이야?
//   ── 모델 호출 2 ──
//   지침 | 너는 재무 도우미야. 시각 판정은 도구로 해.
//   도구 | IsLateNight
//   user | 법인카드를 23시 30분에 썼어. 심야 사용이야?
//   assistant | 도구 요청 IsLateNight(23:30)
//   tool | 도구 결과 True
//   네, 심야 시간대 사용입니다. 증빙을 확인해 주세요.
using BookSamples.Ch01;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch12;

internal static class Ex12_08
{
    public static async Task RunAsync()
    {
        // 에이전트로 만들기 전에 끼운다. 그래야 모델을 부를 때마다 실행된다
        IChatClient chat = LocalAi.CreateChatClient();
        AIAgent agent = chat.AsBuilder()
            .Use(inner => new PromptPeek(inner))
            .Build()
            .AsAIAgent(instructions: "너는 재무 도우미야. 시각 판정은 도구로 해.",
                tools: [AIFunctionFactory.Create(CardRules.IsLateNight)]);   // 1장의 규칙 함수

        Console.WriteLine(await agent.RunAsync("법인카드를 23시 30분에 썼어. 심야 사용이야?"));
    }
}
