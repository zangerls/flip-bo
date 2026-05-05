namespace SkipBo.Api.Auth;

public record CurrentUser(Guid Id, string DisplayName);

public static class CurrentUserExtensions
{
    private const string ItemKey = "CurrentUser";

    public static void SetCurrentUser(this HttpContext ctx, CurrentUser user) => ctx.Items[ItemKey] = user;

    public static CurrentUser GetCurrentUser(this HttpContext ctx)
        => ctx.Items[ItemKey] as CurrentUser
            ?? throw new InvalidOperationException("CurrentUser not set");

    public static void SetCurrentUserName(this HttpContext ctx, string name)
    {
        var user = ctx.GetCurrentUser();
        var renamed = user with { DisplayName = name };
        ctx.SetCurrentUser(renamed);
        var protector = ctx.RequestServices
            .GetRequiredService<Microsoft.AspNetCore.DataProtection.IDataProtectionProvider>()
            .CreateProtector(IdentityCookieMiddleware.Purpose);
        var env = ctx.RequestServices.GetRequiredService<IHostEnvironment>();
        IdentityCookieMiddleware.WriteUser(ctx, renamed, protector, env.IsProduction());
    }
}
