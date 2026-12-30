// 예제 5-3 · 설정에서 값 읽기
// 책: 05-02. 비밀 정보 관리 — 환경 변수와 user-secrets
// AI 서버는 필요 없다
using Microsoft.Extensions.Configuration;

namespace BookSamples.Ch05;

internal static class Ex05_03
{
    public static Task RunAsync()
    {
        IConfiguration config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true)
            .AddUserSecrets<Program>(optional: true)   // 개발 PC에만 있는 값
            .AddEnvironmentVariables()                 // 서버에 둔 값
            .Build();

        string endpoint = config["AI:Internal:Endpoint"]
            ?? throw new InvalidOperationException("AI:Internal:Endpoint 설정이 없습니다.");
        string? apiKey = config["AI:External:ApiKey"]; // 없으면 외부 AI를 쓰지 않는다

        Console.WriteLine($"사내 AI 주소: {endpoint}");
        Console.WriteLine($"외부 AI 키: {(apiKey is null ? "없음 — 외부 AI를 쓰지 않는다" : "있음(값은 찍지 않는다)")}");
        return Task.CompletedTask;
    }
}
