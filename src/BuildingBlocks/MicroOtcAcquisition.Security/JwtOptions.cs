namespace MicroOtcAcquisition.Security;

public sealed class JwtOptions
{
    public string Issuer { get; init; } = "micro-otc-auth";

    public string Audience { get; init; } = "micro-otc";

    public string SigningKey { get; init; } = string.Empty;

    public int AccessTokenMinutes { get; init; } = 60;

    public int RefreshTokenDays { get; init; } = 7;
}
