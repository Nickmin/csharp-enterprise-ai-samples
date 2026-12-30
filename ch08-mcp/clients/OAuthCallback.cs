// 예제 8-4의 부품 · 브라우저를 열고 인가 코드 받기
// 책: 08-04. 보호된 MCP 서버 연결과 인증 — 책에는 이름(OAuthCallback.HandleAsync)만 나온다
using System.Diagnostics;
using System.Net;
using System.Text;
using ModelContextProtocol.Authentication;

namespace BookSamples.Ch08;

/// <summary>로그인 화면을 브라우저로 열고, 로그인을 마친 브라우저가 내 PC로 들고 온 인가 코드를 받는다.</summary>
internal static class OAuthCallback
{
    static readonly TimeSpan Patience = TimeSpan.FromMinutes(3);

    public static async Task<AuthorizationResult?> HandleAsync(AuthorizationCallbackContext login, CancellationToken ct)
    {
        // 서버가 알려 준 주소를 그대로 열게 되므로, 웹 주소가 아니면 열지 않는다
        if (login.AuthorizationUri.Scheme is not ("https" or "http")) return null;

        // 로그인을 마친 브라우저가 돌아올 문. 내 PC 안에서만 통한다
        using HttpListener door = new() { Prefixes = { $"{login.RedirectUri.GetLeftPart(UriPartial.Authority)}/" } };
        door.Start();
        Console.WriteLine($"브라우저에서 로그인해 주세요. {Patience.TotalMinutes:F0}분 동안 기다립니다.");
        Process.Start(new ProcessStartInfo { UseShellExecute = true, FileName = login.AuthorizationUri.AbsoluteUri });

        HttpListenerContext visit = await door.GetContextAsync().WaitAsync(Patience, ct);
        var answer = visit.Request.QueryString;
        bool signedIn = answer["code"] is not null;
        await SayAsync(visit.Response, signedIn ? "로그인했습니다. 이 창은 닫아도 됩니다." : "로그인하지 못했습니다.", ct);
        if (!signedIn)
        {
            Console.WriteLine($"로그인하지 못했습니다: {answer["error"] ?? "인가 코드가 오지 않았습니다"}");
            return null;
        }
        return new() { Code = answer["code"], State = answer["state"], Iss = answer["iss"] };
    }

    static async Task SayAsync(HttpListenerResponse response, string message, CancellationToken ct)
    {
        response.ContentType = "text/plain; charset=utf-8";
        await response.OutputStream.WriteAsync(Encoding.UTF8.GetBytes(message), ct);
        response.Close();
    }
}
