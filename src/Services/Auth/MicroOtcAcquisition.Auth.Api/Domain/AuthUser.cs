namespace MicroOtcAcquisition.Auth.Api.Domain;

public sealed class AuthUser
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public AuthUserType UserType { get; set; }
    public Guid? MerchantId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string NormalizedUserName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? NormalizedEmail { get; set; }
    public string? PhoneNumber { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string PasswordHashAlgorithm { get; set; } = "PBKDF2";
    public string SecurityStamp { get; set; } = Guid.NewGuid().ToString("N");
    public AuthUserStatus Status { get; set; } = AuthUserStatus.Active;
    public int AccessFailedCount { get; set; }
    public DateTimeOffset? LockoutEndUtc { get; set; }
    public DateTimeOffset? LastLoginAtUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public enum AuthUserType
{
    Platform = 1,
    Merchant = 2
}

public enum AuthUserStatus
{
    Pending = 1,
    Active = 2,
    Locked = 3,
    Disabled = 4
}
