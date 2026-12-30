// 예제 22-3 · Azure Functions에 지속성 에이전트 올리기
// 책: 22-03. Azure Functions와 지속성 에이전트
// 필요: Ollama, Azure Functions Core Tools, 작업 스케줄러(Durable Task Scheduler)의 연결 문자열
//       local.settings.sample.json을 local.settings.json으로 복사해 값을 넣고, 이 폴더에서 func start로 실행한다
using System.Runtime.CompilerServices;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting.AzureFunctions;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Hosting;
using OllamaSharp;

IChatClient chatClient = new OllamaApiClient(
    new Uri(Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT") ?? "http://localhost:11434"),
    Environment.GetEnvironmentVariable("OLLAMA_MODEL") ?? "qwen2.5:7b");

AIAgent agent = new PlainMetadataChatClient(chatClient).AsAIAgent(   // 아래에서 만든 포장
    instructions: "보고서 초안을 쓰고 고친다.", name: "Writer");

using IHost app = FunctionsApplication
    .CreateBuilder(args)
    .ConfigureFunctionsWebApplication()
    .ConfigureDurableAgents(o => o.AddAIAgent(agent, timeToLive: TimeSpan.FromHours(1)))
    .Build();
app.Run();
// 호출: POST /api/agents/Writer/run (본문에 질문)

// Ollama가 답에 덧붙이는 걸린 시간(TimeSpan)을 저장할 수 있는 숫자(밀리초)로 바꾼다
internal sealed class PlainMetadataChatClient(IChatClient inner)
    : DelegatingChatClient(inner)
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        CancellationToken ct = default)
    {
        ChatResponse response = await base.GetResponseAsync(messages, options, ct);
        Simplify(response.AdditionalProperties);
        return response;
    }

    public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        await foreach (ChatResponseUpdate update in
            base.GetStreamingResponseAsync(messages, options, ct))
        {
            Simplify(update.AdditionalProperties);
            yield return update;
        }
    }

    static void Simplify(AdditionalPropertiesDictionary? properties)
    {
        if (properties is null) return;
        foreach (var (key, value) in properties.ToList())
            if (value is TimeSpan time) properties[key] = time.TotalMilliseconds;
    }
}
