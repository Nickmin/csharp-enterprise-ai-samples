// 예제 23-5 · 채팅 클라이언트에 Purview 정책 검사 붙이기
// 책: 23-04. 민감 정보 보호와 Microsoft Purview
// 필요: Microsoft Purview를 쓰는 조직의 Azure 로그인, 외부 AI(EXTERNAL_AI_ENDPOINT, EXTERNAL_AI_KEY, EXTERNAL_AI_MODEL)
using System.ClientModel;
using Azure.Core;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Purview;
using Microsoft.Extensions.AI;
using OpenAI;

namespace BookSamples.Ch23;

internal static class Ex23_05
{
    public static async Task RunAsync()
    {
        IChatClient openAiChatClient = CreateExternalClient();
        TokenCredential userCredential = new DefaultAzureCredential();

        // 묻는 글과 답이 모두 검사를 지난다. 정책에 걸리면 모델에 보내지 않는다
        IChatClient guarded = openAiChatClient
            .AsBuilder()
            .WithPurview(userCredential, new PurviewSettings("재무 AI"))   // 조직 정책으로 검사
            .Build();

        AIAgent agent = guarded.AsAIAgent(name: "FinanceHelper", instructions: "재무 절차를 쉽게 설명한다.");
        Console.WriteLine(await agent.RunAsync("예산 전용이 뭐예요?"));
    }

    static IChatClient CreateExternalClient() => new OpenAIClient(
            new ApiKeyCredential(SampleEnv.Require("EXTERNAL_AI_KEY")),
            new OpenAIClientOptions { Endpoint = new Uri(SampleEnv.Require("EXTERNAL_AI_ENDPOINT")) })
        .GetChatClient(SampleEnv.Require("EXTERNAL_AI_MODEL"))
        .AsIChatClient();
}
