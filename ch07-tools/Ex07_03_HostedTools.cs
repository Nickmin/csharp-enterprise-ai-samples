// 예제 7-3 · 호스트형 도구 쓰기 — 웹 검색과 파일 검색(Foundry 프로젝트 기준)
// 책: 07-03. 코드 해석기·파일 검색·웹 검색 도구
// 필요: Microsoft Foundry 프로젝트(FOUNDRY_PROJECT_ENDPOINT)와 Azure 로그인, 파일 검색은 VECTOR_STORE_ID
// 책과 다른 점: VECTOR_STORE_ID 값이 있으면 파일 검색 에이전트에게도 질문해 본다
using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch07;

internal static class Ex07_03
{
    public static async Task RunAsync()
    {
        var project = new AIProjectClient(
            new Uri(SampleEnv.Require("FOUNDRY_PROJECT_ENDPOINT")),
            new DefaultAzureCredential());
        string model = Environment.GetEnvironmentVariable("FOUNDRY_MODEL") ?? "gpt-5.4-mini";

        // 웹 검색: 공개 정보가 필요한 질문에
        AIAgent webAgent = project.AsAIAgent(model, name: "WebResearcher",
            instructions: "공개된 최신 정보를 찾아 출처와 함께 답한다.",
            tools: [new HostedWebSearchTool()]);

        AgentResponse answer = await webAgent.RunAsync(
            "2026년 공공기관 경영평가 편람의 AI 관련 지표를 요약해 줘.");
        Console.WriteLine(answer.Text);

        // 파일 검색: 미리 만든 벡터 저장소 안의 문서에서 찾기
        if (SampleEnv.Get("VECTOR_STORE_ID") is not string vectorStoreId) return;
        AIAgent fileAgent = project.AsAIAgent(model, name: "DocSearcher",
            instructions: "업로드된 공개 자료에서만 찾아 답한다.",
            tools: [new HostedFileSearchTool
                    { Inputs = [new HostedVectorStoreContent(vectorStoreId)] }]);
        Console.WriteLine(await fileAgent.RunAsync("올린 자료의 핵심을 세 줄로 정리해 줘."));
    }
}
