// 예제 8-5 · 재무 규정 에이전트를 MCP 서버로 공개
// 책: 08-05. 에이전트를 MCP 도구로 공개하기
// 필요: Ollama. 직접 실행하지 않고 MCP를 쓰는 프로그램이 띄운다(설정 예: ch08-mcp/files/08-06-mcp-client-config.json)
// 책과 다른 점: 에이전트가 조항을 지어내지 않도록 가상 규정을 찾는 도구(FindArticles)를 달았다
// 주의: stdio 방식은 표준 출력을 통신에 쓴다. 이 프로그램에서는 Console.WriteLine을 쓰지 않는다
using System.ComponentModel;
using BookSamples;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;

SampleEnv.Load();
IChatClient chatClient = LocalAi.CreateChatClient();

AIAgent regulationAgent = chatClient.AsAIAgent(
    name: "RegulationGuide",
    description: "기관 재무 규정을 찾아 쉬운 말로 설명한다.",
    instructions: "규정 근거를 조항 번호와 함께 답한다. 근거가 없으면 없다고 답한다.",
    tools: [AIFunctionFactory.Create(FindArticles, name: "FindArticles")]);

McpServerTool tool = McpServerTool.Create(regulationAgent.AsAIFunction());

HostApplicationBuilder builder = Host.CreateEmptyApplicationBuilder(settings: null);
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()   // stdio로 공개 (HTTP는 08-06절)
    .WithTools([tool]);

await builder.Build().RunAsync();

[Description("재무 규정에서 질문과 관련된 조항을 찾아 원문 그대로 돌려준다.")]
static async Task<string> FindArticles([Description("찾을 내용")] string question)
{
    var hits = await new RegulationIndex().SearchAsync(question, top: 3, minScore: 0.2);
    return hits.Count == 0 ? "관련 조항이 없습니다." : string.Join("\n", hits.Select(h => $"[{h.Source}] {h.Text}"));
}
