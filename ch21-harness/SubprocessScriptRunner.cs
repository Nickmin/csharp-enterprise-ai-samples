// 예제 21-7의 부품 · 스킬 폴더의 스크립트를 실행하는 곳(실습용)
// 책: 21-05. Agent Skills로 업무 지식 묶기 — 책에는 이름만 나온다
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Microsoft.Agents.AI;

namespace BookSamples.Ch21;

/// <summary>스킬에 든 파이썬 파일을 다른 프로세스로 돌리고 화면에 찍은 글을 돌려준다. 10초를 넘기면 멈춘다.</summary>
internal static class SubprocessScriptRunner
{
    static readonly TimeSpan Limit = TimeSpan.FromSeconds(10);

    public static async Task<object?> RunAsync(AgentFileSkill skill, AgentFileSkillScript script,
        JsonElement? arguments, IServiceProvider? services, CancellationToken ct)
    {
        if (!script.FullPath.EndsWith(".py", StringComparison.OrdinalIgnoreCase))
            return "파이썬 파일만 실행합니다.";

        // 모델이 넘긴 값은 명령 줄에 이어 붙이지 않고 인자 목록으로 건넨다. 값에 명령이 섞여 와도 글자로만 다룬다
        string[] values = arguments is { ValueKind: JsonValueKind.Array } given
            ? [.. given.EnumerateArray().Select(v => v.ToString())] : [];
        var start = new ProcessStartInfo(OperatingSystem.IsWindows() ? "python" : "python3", [script.FullPath, .. values])
        {
            WorkingDirectory = Path.GetDirectoryName(script.FullPath),
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
        };

        using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct);
        limit.CancelAfter(Limit);
        using Process python = Process.Start(start)!;
        try
        {
            Task<string> printed = python.StandardOutput.ReadToEndAsync(limit.Token);
            Task<string> complained = python.StandardError.ReadToEndAsync(limit.Token);
            await python.WaitForExitAsync(limit.Token);
            string text = python.ExitCode == 0 ? await printed : $"스크립트가 실패했습니다: {await complained}";
            return text.Trim();
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            python.Kill(entireProcessTree: true);
            return $"{Limit.TotalSeconds:F0}초 안에 끝나지 않아 멈췄습니다.";
        }
    }
}
