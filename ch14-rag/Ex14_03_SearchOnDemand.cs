// 예제 14-3 · 필요할 때 검색 + 출처 표시 규칙
// 책: 14-03. 검색 시점과 출처 인용
// 필요: Ollama(도구 호출을 지원하는 모델)
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using static BookSamples.Ch14.Ex14_02;   // 예제 14-2의 SearchRegulationsAsync

namespace BookSamples.Ch14;

internal static class Ex14_03
{
    public static async Task RunAsync()
    {
        IChatClient chatClient = LocalAi.CreateChatClient();

        var onDemand = new TextSearchProviderOptions
        {
            SearchTime = TextSearchProviderOptions.TextSearchBehavior.OnDemandFunctionCalling,
            FunctionToolName = "SearchRegulations",
            FunctionToolDescription = "기관 재무 규정에서 질문과 관련된 조항을 찾는다.",
            CitationsPrompt = "답의 끝에 [출처: 규정명 조항] 형식으로 근거를 밝혀라."
        };

        AIAgent helper = chatClient.AsAIAgent(new ChatClientAgentOptions
        {
            Name = "GeneralHelper",
            ChatOptions = new() { Instructions = "규정 질문이면 SearchRegulations를 먼저 써라." },
            AIContextProviders = [new TextSearchProvider(SearchRegulationsAsync, onDemand)]
        });

        Console.WriteLine(await helper.RunAsync("안녕하세요?"));                          // 검색하지 않아도 되는 질문
        Console.WriteLine(await helper.RunAsync("업무추진비로 직원 생일 선물을 사도 되나요?"));   // 검색해야 하는 질문
    }
}
