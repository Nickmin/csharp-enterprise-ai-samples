using System.Net;
using System.Text;
using System.Text.Json;
using OllamaSharp.Models.Exceptions;

namespace BookSamples;

/// <summary>실행할 수 있는 예제 하나. 번호는 책의 예제 번호와 같다.</summary>
public sealed record Example(string Number, string Title, Func<Task> RunAsync);

/// <summary>예제를 돌릴 준비가 덜 되었을 때 던진다. 실행 메뉴가 받아서 안내문만 보여 준다.</summary>
public class NotReadyException(string message) : InvalidOperationException(message);

/// <summary>
/// 장마다 있는 Program.cs가 쓰는 작은 실행 메뉴.
/// 번호를 주면 바로 실행하고(dotnet run -- 7-1), 주지 않으면 목록을 보여 주고 묻는다.
/// </summary>
public static class ExampleMenu
{
    public static async Task<int> RunAsync(string[] args, string chapter, params Example[] examples)
    {
        Console.OutputEncoding = Encoding.UTF8;                    // 한글이 깨지지 않게
        Directory.SetCurrentDirectory(AppContext.BaseDirectory);   // 예시 자료는 실행 폴더에 함께 있다
        SampleEnv.Load();

        string? number = args.FirstOrDefault();
        if (number is null)
        {
            Console.WriteLine($"[{chapter}]");
            foreach (Example e in examples)
                Console.WriteLine($"  {e.Number,-6} {e.Title}");
            Console.Write("실행할 예제 번호> ");
            number = Console.ReadLine()?.Trim();
        }

        Example? example = examples.FirstOrDefault(e => e.Number == number);
        if (example is null)
        {
            Console.Error.WriteLine($"'{number}' 예제가 없습니다. 있는 번호: {string.Join(", ", examples.Select(e => e.Number))}");
            return 1;
        }

        Console.WriteLine($"── 예제 {example.Number} · {example.Title}");
        try
        {
            await example.RunAsync();
            return 0;
        }
        catch (Exception ex) when (Explain(ex) is { } advice)
        {
            Console.Error.WriteLine($"\n{advice}");
            return 2;
        }
    }

    // 처음 실행할 때 자주 만나는 오류는 까닭과 해결 방법을 알려 준다. 그 밖의 오류는 그대로 보인다
    static string? Explain(Exception ex) => ex switch
    {
        NotReadyException => ex.Message,
        HttpRequestException { StatusCode: HttpStatusCode.NotFound } => $"""
            서버는 켜져 있지만 모델이나 주소를 찾지 못했습니다(404).
            AI가 답하는 예제라면 모델을 받아 두었는지 확인하세요. 받은 모델은 ollama list로 보고, 없으면 아래처럼 받습니다.
              ollama pull {SampleEnv.Get("OLLAMA_MODEL")}
            """,
        HttpRequestException { StatusCode: { } status } => $"서버가 요청을 거절했습니다({(int)status}). 주소와 키를 확인하세요.",
        HttpRequestException => $"""
            서버에 연결하지 못했습니다: {ex.Message}
            AI가 답하는 예제라면 Ollama가 켜져 있는지 확인하세요. 지금 찾는 주소는 {SampleEnv.Get("OLLAMA_ENDPOINT")}입니다.
            """,
        TaskCanceledException { InnerException: TimeoutException } => """
            답을 기다리다 시간이 넘었습니다. 그래픽 카드 없이 돌리면 첫 답이 늦을 수 있습니다.
            한 번 더 실행하거나, OLLAMA_MODEL에 더 작은 모델을 넣어 보세요.
            """,
        OllamaException => $"""
            모델이 요청을 처리하지 못했습니다: {ex.Message}
            도구를 쓰는 예제에는 도구 호출을 지원하는 모델이 필요합니다(기본값 qwen2.5:7b는 지원합니다).
            """,
        JsonException => """
            모델의 답이 정해 둔 양식과 맞지 않습니다. 작은 모델에서는 가끔 있는 일입니다.
            다시 실행하거나, OLLAMA_MODEL에 더 큰 모델을 넣어 보세요.
            """,
        { InnerException: { } inner } => Explain(inner),
        _ => null,
    };
}
