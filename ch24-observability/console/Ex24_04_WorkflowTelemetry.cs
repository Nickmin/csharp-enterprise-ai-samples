// 예제 24-4 · 워크플로에 추적 붙이기
// 책: 24-03. 워크플로 관찰 가능성
// AI 서버는 필요 없다. 추적을 그림으로 보려면 대시보드를 먼저 띄운다(예제 24-2)
// 책과 다른 점: 추적 이름을 하는 일에 맞춰 문서 변환기(NoticeConverter)로 적었다
using System.Diagnostics;
using Microsoft.Agents.AI.Workflows;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace BookSamples.Ch24;

internal static class Ex24_04
{
    private static readonly ActivitySource s_source = new("MyOrg.NoticeConverter");

    public static async Task RunAsync()
    {
        string otlp = SampleEnv.Get("OTEL_EXPORTER_OTLP_ENDPOINT") ?? "http://localhost:4317";

        using var tracing = Sdk.CreateTracerProviderBuilder()
            .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("NoticeConverter"))
            .AddSource("MyOrg.NoticeConverter")
            .AddSource("Microsoft.Agents.AI.Workflows*")       // 워크플로가 내는 구간
            .AddOtlpExporter(o => o.Endpoint = new Uri(otlp))
            .Build();
        using IDisposable printer = Tracing.PrintSpansOf(s_source.Name);

        StepExecutor read = new("Read"), extract = new("Extract"), aiFill = new("AiFill"), check = new("Check");

        Workflow workflow = new WorkflowBuilder(read)
            .AddEdge(read, extract)
            .AddEdge(extract, aiFill)
            .AddEdge(aiFill, check)
            .WithOutputFrom(check)
            .WithOpenTelemetry(activitySource: s_source)       // 실행기마다 구간
            .Build();

        await using (Run run = await InProcessExecution.RunAsync(workflow, "notice-01"))
        {
            foreach (WorkflowOutputEvent output in run.NewEvents.OfType<WorkflowOutputEvent>())
                Console.WriteLine($"완료: {output.Data}");
        }
        tracing.ForceFlush();
    }
}

/// <summary>하는 일 대신 잠깐 쉬고, 거쳐 간 단계 이름만 덧붙인다. 단계마다 걸리는 시간을 다르게 했다.</summary>
internal sealed class StepExecutor(string id) : Executor<string, string>(id)
{
    public override async ValueTask<string> HandleAsync(
        string message, IWorkflowContext context, CancellationToken ct = default)
    {
        await Task.Delay(Id.Length * 10, ct);
        return $"{message} → {Id}";
    }
}
