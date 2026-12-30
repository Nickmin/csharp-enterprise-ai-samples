// 예제 24-1 · 에이전트와 채팅 클라이언트에 추적 붙이기
// 책: 24-01. OpenTelemetry로 에이전트 추적하기
// 필요: Ollama(도구 호출을 지원하는 모델). 추적을 그림으로 보려면 대시보드를 먼저 띄운다(예제 24-2)
// 책과 다른 점: 대시보드가 없어도 볼 수 있게 끝난 구간의 이름을 화면에도 찍는다(Tracing.cs)
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace BookSamples.Ch24;

internal static class Ex24_01
{
    public static async Task RunAsync()
    {
        IChatClient chat = LocalAi.CreateChatClient();
        AIFunction queryTool = AIFunctionFactory.Create(new SampleBizTool().RunSelectAsync);

        const string Source = "MyOrg.FinanceAI";
        string otlp = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT")
                      ?? "http://localhost:4317";

        using var tracing = Sdk.CreateTracerProviderBuilder()
            .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("FinanceAI"))
            .AddSource(Source)
            .AddOtlpExporter(o => o.Endpoint = new Uri(otlp))   // 신호를 보낼 곳
            .Build();
        using IDisposable printer = Tracing.PrintSpansOf(Source);

        // 질문과 답의 내용은 추적에 담지 않는다(EnableSensitiveData = false)
        IChatClient traced = chat.AsBuilder()
            .UseFunctionInvocation()
            .UseOpenTelemetry(sourceName: Source, configure: c => c.EnableSensitiveData = false)
            .Build();                                            // 모델 호출 구간

        AIAgent agent = traced
            .AsAIAgent(name: "FinanceHelper",
                       instructions: "너는 재무 도우미야. 숫자는 도구로 조회해서 한국어로 답해.", tools: [queryTool])
            .AsBuilder()
            .UseOpenTelemetry(sourceName: Source, configure: c => c.EnableSensitiveData = false)
            .Build();                                            // 에이전트·도구 구간

        Console.WriteLine(await agent.RunAsync("집행률이 가장 높은 부서는 어디인가요?"));

        tracing.ForceFlush();   // 콘솔 프로그램은 곧 끝나므로 남은 신호를 마저 보낸다
        Console.WriteLine($"추적을 보낸 곳: {otlp}");
    }
}
