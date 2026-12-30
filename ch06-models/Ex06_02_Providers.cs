// 예제 6-2 · 세 곳에 붙는 법 — OpenAI, Azure OpenAI, OpenAI 호환 게이트웨이
// 책: 06-02. Azure OpenAI·OpenAI 연결
// 필요: 세 곳 가운데 값을 넣은 곳만 실행한다
//   OpenAI        OPENAI_API_KEY
//   Azure OpenAI  AZURE_OPENAI_ENDPOINT, AZURE_OPENAI_DEPLOYMENT_NAME, AZURE_OPENAI_TOKEN_SCOPE
//   게이트웨이     GATEWAY_ENDPOINT, GATEWAY_API_KEY, GATEWAY_MODEL
// 책과 다른 점: 저장소에는 외부 주소를 적지 않으므로, 책에 주소로 적힌 ②의 토큰 범위도 환경 변수에서 읽는다
#pragma warning disable OPENAI001   // ②의 토큰 인증 생성자가 아직 실험 단계
using System.ClientModel;
using System.ClientModel.Primitives;
using Azure.Identity;
using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;                  // GetChatClient 뒤의 AsAIAgent가 여기 있다

namespace BookSamples.Ch06;

internal static class Ex06_02
{
    static string Env(string n) => SampleEnv.Require(n);   // 값이 없으면 안내하고 멈춘다

    public static async Task RunAsync()
    {
        if (IsReady("OpenAI", "OPENAI_API_KEY"))
        {
            // ① OpenAI: API 키 하나면 된다
            AIAgent openAi = new OpenAIClient(Env("OPENAI_API_KEY"))
                .GetChatClient("gpt-5.4-mini")
                .AsAIAgent(instructions: "너는 재무 도우미야.");
            await AskAsync(openAi);
        }

        if (IsReady("Azure OpenAI", "AZURE_OPENAI_ENDPOINT"))
        {
            // ② Azure OpenAI: 리소스 주소 뒤에 /openai/v1/, 인증은 Entra ID(키 없이)
            var azureEndpoint = new Uri(Env("AZURE_OPENAI_ENDPOINT").TrimEnd('/') + "/openai/v1/");
            AIAgent azure = new OpenAIClient(
                    new BearerTokenPolicy(new DefaultAzureCredential(),
                                          Env("AZURE_OPENAI_TOKEN_SCOPE")),
                    new OpenAIClientOptions { Endpoint = azureEndpoint })
                .GetChatClient(Env("AZURE_OPENAI_DEPLOYMENT_NAME"))   // 모델명 아닌 '배포 이름'
                .AsAIAgent(instructions: "너는 재무 도우미야.");
            await AskAsync(azure);
        }

        if (IsReady("게이트웨이", "GATEWAY_ENDPOINT"))
        {
            // ③ OpenAI 호환 게이트웨이: 업체가 준 주소와 키
            AIAgent gateway = new OpenAIClient(
                    new ApiKeyCredential(Env("GATEWAY_API_KEY")),
                    new OpenAIClientOptions { Endpoint = new Uri(Env("GATEWAY_ENDPOINT")) })
                .GetChatClient(Env("GATEWAY_MODEL"))
                .AsAIAgent(instructions: "너는 재무 도우미야.");
            await AskAsync(gateway);
        }
    }

    static bool IsReady(string name, string key)
    {
        bool ready = SampleEnv.Get(key) is not null;
        Console.WriteLine(ready ? $"[{name}]" : $"[{name}] {key} 값이 없어 건너뜁니다.");
        return ready;
    }

    static async Task AskAsync(AIAgent agent) =>
        Console.WriteLine(await agent.RunAsync("예산 전용이 뭐예요? 한 문장으로."));
}
