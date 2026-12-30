using Microsoft.Extensions.Configuration;

namespace BookSamples;

/// <summary>꼭 있어야 하는 설정값이 비었을 때 던진다.</summary>
public sealed class MissingSettingException(string name) : NotReadyException($"""
    {name} 값이 없습니다. 환경 변수로 넣거나, 아래 명령으로 내 PC에만 저장하세요.
      dotnet user-secrets set {name} "<값>" --id {SampleEnv.SecretsId}
    """);

/// <summary>
/// 예제가 쓰는 주소·모델 이름·키를 읽는 곳. 소스에는 비밀값을 적지 않는다.
/// 찾는 순서는 ① 환경 변수 ② user-secrets ③ 기본값이고, 비밀값에는 기본값이 없다.
/// </summary>
public static class SampleEnv
{
    public const string SecretsId = "csharp-enterprise-ai-samples";

    // 책은 같은 값을 환경 변수 이름으로도, 설정 파일 이름(AI:Internal:Endpoint)으로도 부른다.
    // 어느 쪽에 넣어도 통하도록 두 이름을 한 줄에 적는다
    sealed record Setting(string Env, string? Config = null, string? Default = null);

    static readonly Setting[] Settings =
    [
        new("OLLAMA_ENDPOINT", "AI:Internal:Endpoint", "http://localhost:11434"),   // 내 PC의 Ollama
        new("INTERNAL_AI_ENDPOINT", "AI:Internal:Endpoint"),                        // 3장: 예제 3-2가 부르는 이름
        new("OLLAMA_MODEL", "AI:Internal:ChatModel", "qwen2.5:7b"),                 // 5장: 실습용 대화 모델
        new("OLLAMA_THINKING_MODEL", Default: "qwen3.5:9b"),                        // 6장: 생각 모드가 있는 모델
        new("OLLAMA_VISION_MODEL", Default: "qwen2.5vl:7b"),                        // 14장: 이미지를 읽는 모델
        new("OLLAMA_EMBEDDING_MODEL", "AI:Internal:EmbeddingModel", "bge-m3"),      // 15장: 임베딩 모델(1024차원)
        new("EXTERNAL_AI_ENDPOINT", "AI:External:Endpoint"),
        new("EXTERNAL_AI_MODEL", "AI:External:Model"),
        new("EXTERNAL_AI_KEY", "AI:External:ApiKey"),
    ];

    /// <summary>비어 있는 자리만 채운다. 이미 있는 환경 변수는 바꾸지 않는다.</summary>
    public static void Load()
    {
        IConfiguration secrets = new ConfigurationBuilder().AddUserSecrets(SecretsId).Build();
        foreach ((string key, string? value) in secrets.AsEnumerable())
            Fill(ToEnvName(key), value);

        foreach (Setting s in Settings)
        {
            string config = ToEnvName(s.Config ?? s.Env);
            string? value = Get(s.Env) ?? Get(config) ?? s.Default;
            Fill(s.Env, value);
            Fill(config, value);
        }
    }

    /// <summary>값이 없으면 null.</summary>
    public static string? Get(string name) =>
        Environment.GetEnvironmentVariable(name) is { } value && !string.IsNullOrWhiteSpace(value) ? value : null;

    /// <summary>값이 없으면 넣는 방법을 알려 주고 멈춘다.</summary>
    public static string Require(string name) => Get(name) ?? throw new MissingSettingException(name);

    // 환경 변수 이름에는 콜론을 쓸 수 없어 밑줄 두 개로 바꾼다(책 5-2)
    static string ToEnvName(string key) => key.Replace(":", "__");

    static void Fill(string name, string? value)
    {
        if (value is not null && Get(name) is null) Environment.SetEnvironmentVariable(name, value);
    }
}
