using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;

namespace SkipBo.Api.Auth;

public class IdentityCookieMiddleware(RequestDelegate next, IDataProtectionProvider provider)
{
    public const string CookieName = "skipbo_id";
    internal const string Purpose = "SkipBo.Identity.v1";

    private static readonly char[] NameAlphabet =
        "ABCDEFGHJKLMNPQRSTUVWXYZ".ToCharArray();

    private readonly IDataProtector _protector = provider.CreateProtector(Purpose);

    public async Task Invoke(HttpContext ctx)
    {
        CurrentUser? user = TryRead(ctx);
        if (user == null)
        {
            user = new CurrentUser(Guid.NewGuid(), GenerateDisplayName());
            Write(ctx, user);
        }

        ctx.SetCurrentUser(user);
        await next(ctx);
    }

    private CurrentUser? TryRead(HttpContext ctx)
    {
        if (!ctx.Request.Cookies.TryGetValue(CookieName, out var protectedValue) || string.IsNullOrEmpty(protectedValue))
        {
            return null;
        }

        try
        {
            var json = _protector.Unprotect(protectedValue);
            return JsonSerializer.Deserialize<CurrentUser>(json);
        }
        catch
        {
            return null;
        }
    }

    private void Write(HttpContext ctx, CurrentUser user) => WriteUser(ctx, user, _protector);

    public static void WriteUser(HttpContext ctx, CurrentUser user, IDataProtector protector)
    {
        var json = JsonSerializer.Serialize(user);
        var protectedValue = protector.Protect(json);

        ctx.Response.Cookies.Append(CookieName, protectedValue, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Lax,
            Secure = !ctx.Request.Host.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase),
            Expires = DateTimeOffset.UtcNow.AddDays(7),
            IsEssential = true,
            Path = "/",
        });
    }

    private static string GenerateDisplayName()
    {
        string suffix = "";
        for (int i = 0; i < 4; i++)
            suffix += NameAlphabet[Random.Shared.Next(NameAlphabet.Length)];
        return $"Player-{suffix}";
    }
}
