// 예제 8-8 · 키를 확인해 이름과 역할 정하기
// 책: 08-06. 사내망에 여는 MCP 서버
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace BookSamples.Ch08.Hub;

// 설정에 적는 키 하나: 쓰는 곳의 이름, 역할, 키의 지문(SHA-256)
public sealed record McpKey(string Name, string Role, string Sha256);

public sealed class ApiKeyAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger,
    UrlEncoder encoder, IConfiguration config)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync() =>
        Task.FromResult(Check(Request.Headers["X-Api-Key"].ToString()));

    private AuthenticateResult Check(string sent)
    {
        if (sent == "") return AuthenticateResult.NoResult();

        // 받은 키의 지문을 떠서 견준다. 키 원문은 서버에도 두지 않는다
        byte[] print = SHA256.HashData(Encoding.UTF8.GetBytes(sent));
        bool Same(McpKey k) => CryptographicOperations.FixedTimeEquals(
            print, Convert.FromHexString(k.Sha256));
        var who = config.GetSection("McpKeys").Get<McpKey[]>()?.FirstOrDefault(Same);
        if (who is null) return AuthenticateResult.Fail("등록되지 않은 키");

        var id = new ClaimsIdentity([new(ClaimTypes.Name, who.Name),
            new(ClaimTypes.Role, who.Role)], Scheme.Name);
        return AuthenticateResult.Success(new(new ClaimsPrincipal(id), Scheme.Name));
    }
}

/// <summary>새 키를 만들고 지문을 뜨는 도우미. 예제 8-9와 8-10이 쓴다.</summary>
internal static class NewKey
{
    /// <summary>짐작할 수 없는 새 키. 쓰는 곳에 한 번만 건넨다.</summary>
    public static string Create() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    /// <summary>키의 지문. 지문으로는 원래 키를 알아낼 수 없어 설정에 적어도 된다.</summary>
    public static string PrintOf(string key) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
}
