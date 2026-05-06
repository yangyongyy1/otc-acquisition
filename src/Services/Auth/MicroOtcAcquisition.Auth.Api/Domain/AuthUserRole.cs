namespace MicroOtcAcquisition.Auth.Api.Domain;

public sealed class AuthUserRole
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; init; } = DateTimeOffset.UtcNow;
}
