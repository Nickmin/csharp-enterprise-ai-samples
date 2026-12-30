// 예제 8-3 · 호스트된 MCP 도구
// 책: 08-03. 호스트된 MCP 도구 사용하기
// 필요: Azure OpenAI(AZURE_OPENAI_ENDPOINT, AZURE_OPENAI_TOKEN_SCOPE)와 Azure 로그인,
//       모델이 직접 부를 공개 MCP 서버의 주소(HOSTED_MCP_URL)
// 책과 다른 점: 저장소에는 외부 주소를 적지 않으므로, 책에 적힌 서버 주소와 토큰 범위를 환경 변수에서 읽는다
#pragma warning disable OPENAI001   // 응답(Responses) 클라이언트가 아직 실험 단계
using System.ClientModel.Primitives;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Responses;             // GetResponsesClient 뒤의 AsAIAgent가 여기 있다

namespace BookSamples.Ch08;

internal static class Ex08_03
{
    public static async Task RunAsync()
    {
        // 이 서버는 내 프로그램이 아니라 모델 쪽에서 부른다. 믿을 수 있는 공개 서버만 쓴다
        var mcpTool = new HostedMcpServerTool(
            serverName: "microsoft_learn",
            serverAddress: SampleEnv.Require("HOSTED_MCP_URL"))
        {
            AllowedTools = ["microsoft_docs_search"],                  // 이 도구만 허용
            // 읽기 전용 도구라 승인 생략
            ApprovalMode = HostedMcpServerToolApprovalMode.NeverRequire
        };

        var endpoint = new Uri(SampleEnv.Require("AZURE_OPENAI_ENDPOINT")
            .TrimEnd('/') + "/openai/v1/");

        AIAgent agent = new OpenAIClient(
                new BearerTokenPolicy(new DefaultAzureCredential(),
                                      SampleEnv.Require("AZURE_OPENAI_TOKEN_SCOPE")),
                new OpenAIClientOptions { Endpoint = endpoint })
            .GetResponsesClient()
            .AsAIAgent(model: "gpt-5.4-mini", name: "LearnAgent",
                       instructions: "Microsoft Learn 문서만 검색해 답한다.",
                       tools: [mcpTool]);

        Console.WriteLine(await agent.RunAsync(
            "Agent Framework에서 MCP 도구를 붙이는 방법을 요약해 줘."));
    }
}
