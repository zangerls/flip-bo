namespace SkipBo.Api.Auth;

public record CurrentUser(Guid Id, string DisplayName);

public static class CurrentUserExtensions
{
    private const string ItemKey = "CurrentUser";

    public static void SetCurrentUser(this HttpContext ctx, CurrentUser user) => ctx.Items[ItemKey] = user;

    public static CurrentUser GetCurrentUser(this HttpContext ctx)
        => ctx.Items[ItemKey] as CurrentUser
            ?? throw new InvalidOperationException("CurrentUser not set");
}
