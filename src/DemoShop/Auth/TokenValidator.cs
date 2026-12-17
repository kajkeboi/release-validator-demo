namespace DemoShop.Auth;

/// <summary>Checks access token lifetimes.</summary>
public sealed class TokenValidator(TimeProvider clock)
{
    public static readonly TimeSpan ClockSkew = TimeSpan.FromMinutes(2);

    public bool IsValid(DateTimeOffset expiresAt) => clock.GetUtcNow() <= expiresAt + ClockSkew;
}
