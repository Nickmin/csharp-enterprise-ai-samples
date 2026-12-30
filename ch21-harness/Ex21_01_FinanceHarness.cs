// 예제 21-1 · 사내 AI로 만든 하네스 에이전트
// 예제 A-1  · 실험 경고는 필요한 파일에서만 끈다(바로 아래 #pragma 줄)
// 책: 21-01. 하네스 에이전트 이해하기 / 부록 1. 버전 노트
// 필요: Ollama(도구 호출을 지원하는 모델). 작은 모델은 계획을 끝까지 지키지 못할 수 있다
// 책과 다른 점: 파일 메모리를 책의 D 드라이브 대신 실행 폴더의 work/agent-files에 둔다
#pragma warning disable MAAI001   // 실험 단계 API 경고 끄기
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace BookSamples.Ch21;

internal static class Ex21_01
{
    public static async Task RunAsync()
    {
        AIAgent agent = CreateAgent();
        AgentSession session = await agent.CreateSessionAsync();
        Console.WriteLine(await agent.RunAsync("올해 예산보다 많이 쓴 부서가 있는지 점검해 줘.", session));
    }

    // 예제 21-2와 21-5도 같은 에이전트를 쓰도록 따로 떼어 두었다
    internal static AIAgent CreateAgent()
    {
        IChatClient chat = LocalAi.CreateChatClient();
        var bizTool = new SampleBizTool();   // DB에 붙이려면 16장의 BizQueryTool로 바꾼다

        AIAgent agent = chat.AsHarnessAgent(new HarnessAgentOptions
        {
            Name = "YearEndChecker",
            Description = "연말 결산 전 점검 과제를 계획하고 처리하는 에이전트",
            MaxContextWindowTokens = 32_768,     // 사내 AI의 실제 컨텍스트 크기에 맞춘다
            MaxOutputTokens = 4_096,
            DisableWebSearch = true,             // 인터넷이 없는 곳: 웹 검색 도구를 쓰지 않는다
            FileMemoryStore = new FileSystemAgentFileStore(Path.GetFullPath("work/agent-files")),
            LoopAgentOptions = new LoopAgentOptions { MaxIterations = 8 },   // 안전 상한
            ChatOptions = new ChatOptions
            {
                Instructions = File.ReadAllText("Prompts/year-end-checker.md"),
                Tools = [AIFunctionFactory.Create(bizTool.RunSelectAsync)],   // 16장의 조회 도구
                MaxOutputTokens = 4_096,
            },
        });
        return agent;
    }
}
