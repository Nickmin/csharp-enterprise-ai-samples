// 예제 14-4 · 영수증 사진에서 값 뽑기
// 책: 14-04. 이미지 입력 다루기 — 멀티모달
// 필요: 이미지를 읽는 Ollama 모델(OLLAMA_VISION_MODEL). 사진은 만들어 낸 가상 영수증(data/receipt.jpg)
using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch14;

internal static class Ex14_04
{
    public static async Task RunAsync()
    {
        AIAgent visionAgent = LocalAi
            .CreateChatClient(SampleEnv.Require("OLLAMA_VISION_MODEL"))
            .AsAIAgent(instructions: "영수증에 적힌 값만 읽는다. 보이지 않는 값은 지어내지 않는다.", name: "ReceiptReader");

        ChatMessage message = new(ChatRole.User,
        [
            new TextContent("이 영수증의 사용 일시, 가맹점, 업종, 합계 금액을 읽어 줘."),
            await DataContent.LoadFromAsync("data/receipt.jpg")
        ]);

        AgentResponse<ReceiptInfo> r = await visionAgent.RunAsync<ReceiptInfo>(message);
        Console.WriteLine($"{r.Result.UsedAt} {r.Result.Merchant} {r.Result.Amount:N0}원");
    }
}

public sealed class ReceiptInfo
{
    [Description("사용 일시, 예: 2026-12-03 23:40")]
    public string UsedAt { get; set; } = "";
    [Description("가맹점 이름")] public string Merchant { get; set; } = "";
    [Description("업종, 예: 음식점")] public string Category { get; set; } = "";
    [Description("합계 금액(원), 숫자만")] public long Amount { get; set; }
}
