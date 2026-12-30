// 예제 8-2 · 파일 시스템 MCP 서버를 에이전트에 붙이기
// 책: 08-02. 로컬 MCP 도구 연결하기
// 필요: Ollama(도구 호출을 지원하는 모델), Node.js(npx)
// 책과 다른 점: 규정 폴더를 이 프로젝트의 data/regulations(가상 규정)로 바꾸고(REGULATION_DIR로 바꿀 수 있다),
//              모델이 폴더를 찾아 헤매지 않도록 그 위치를 지침에 적었다
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;

namespace BookSamples.Ch08;

internal static class Ex08_02
{
    public static async Task RunAsync()
    {
        IChatClient chatClient = LocalAi.CreateChatClient();
        string folder = SampleEnv.Get("REGULATION_DIR") ?? Path.GetFullPath("data/regulations");

        // MCP 서버를 자식 프로세스로 띄우고 stdio로 연결한다
        await using var mcpClient = await McpClient.CreateAsync(new StdioClientTransport(new()
        {
            Name = "RegulationFiles",
            Command = "npx",
            Arguments = ["-y", "@modelcontextprotocol/server-filesystem", folder],
        }));

        IList<McpClientTool> mcpTools = await mcpClient.ListToolsAsync();
        foreach (McpClientTool tool in mcpTools)
            Console.WriteLine($"- {tool.Name}: {tool.Description}");

        AIAgent agent = chatClient.AsAIAgent(
            instructions: $"규정 폴더({folder})의 파일만 근거로 답한다. 파일 이름과 조항을 함께 밝힌다.",
            tools: [.. mcpTools]);

        Console.WriteLine(await agent.RunAsync("여비 규정에서 숙박비 상한을 찾아 줘."));
    }
}
