// 예제 7-1 · 법인카드 규칙을 도구로 단 에이전트
// 책: 07-01. 함수 도구 만들기
// 필요: Ollama(도구 호출을 지원하는 모델)
// 책과 다른 점: 어떤 도구가 불렸는지 보이도록 도구마다 한 줄씩 찍는다
using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace BookSamples.Ch07;

internal static class Ex07_01
{
    public static async Task RunAsync()
    {
        IChatClient chatClient = new OllamaApiClient(
            new Uri(Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT")!),
            Environment.GetEnvironmentVariable("OLLAMA_MODEL")!);

        AIAgent agent = chatClient.AsAIAgent(
            instructions: "너는 법인카드 규정 도우미야. 시각과 한도는 반드시 도구로 확인해.",
            tools: [AIFunctionFactory.Create(CardRules.IsLateNight),
                    AIFunctionFactory.Create(CardRules.GetDailyLimit)]);

        Console.WriteLine(await agent.RunAsync(
            "법인카드를 밤 11시 30분에 음식점에서 썼어. 문제 있어?"));
    }
}

public static class CardRules
{
    [Description("법인카드 사용 시각이 심야(23:00~06:00)인지 판정한다.")]
    public static bool IsLateNight([Description("사용 시각, 예: 23:30")] string time)
    {
        Console.WriteLine($"  [도구] IsLateNight({time})");
        var t = TimeOnly.Parse(time);
        return t >= new TimeOnly(23, 0) || t < new TimeOnly(6, 0);
    }

    [Description("업종별 1회 사용 한도(원)를 돌려준다. 모르는 업종이면 -1.")]
    public static int GetDailyLimit([Description("업종, 예: 음식점")] string category)
    {
        Console.WriteLine($"  [도구] GetDailyLimit({category})");
        return category switch
        {
            "음식점" => 300_000,   // 예시 금액이다. 기관의 규정에 맞게 바꾼다
            "숙박" => 150_000,
            "문구" => 100_000,
            _ => -1
        };
    }
}
