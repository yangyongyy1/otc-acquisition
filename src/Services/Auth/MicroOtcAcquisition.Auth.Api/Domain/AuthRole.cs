namespace MicroOtcAcquisition.Auth.Api.Domain;

public sealed class AuthRole
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public AuthUserType Scope { get; set; }
    public Guid? MerchantId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsSystem { get; set; }
    public bool IsEnabled { get; set; } = true;
    public DateTimeOffset CreatedAtUtc { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
