using MicroOtcAcquisition.Auth.Api.Domain;

namespace MicroOtcAcquisition.Auth.Api.Contracts;

public sealed record LoginRequest(string UserName, string Password);

public sealed record RefreshTokenRequest(string RefreshToken);

public sealed record AuthTokenResponse(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAtUtc,
    AuthUserProfile User);

public sealed record AuthUserProfile(
    Guid Id,
    string UserName,
    string DisplayName,
    AuthUserType UserType,
    Guid? MerchantId,
    string Status,
    string[] Roles,
    string[] Permissions);

public sealed record CreatePlatformUserRequest(
    string UserName,
    string Password,
    string DisplayName,
    string? Email,
    string? PhoneNumber,
    Guid[]? RoleIds);

public sealed record UserSummary(
    Guid Id,
    string UserName,
    string DisplayName,
    AuthUserType UserType,
    Guid? MerchantId,
    string? Email,
    string? PhoneNumber,
    string Status,
    string[] Roles,
    DateTimeOffset CreatedAtUtc);

public sealed record CreateRoleRequest(
    string Code,
    string Name,
    string? Description,
    AuthUserType Scope,
    Guid? MerchantId);

public sealed record RoleSummary(
    Guid Id,
    string Code,
    string Name,
    AuthUserType Scope,
    Guid? MerchantId,
    bool IsSystem,
    bool IsEnabled,
    string[] Permissions);

public sealed record CreatePermissionRequest(
    string Code,
    string Name,
    string Module,
    string? Description);

public sealed record PermissionSummary(
    Guid Id,
    string Code,
    string Name,
    string Module,
    bool IsEnabled);

public sealed record AssignRolePermissionsRequest(Guid[] PermissionIds);

public sealed record AssignUserRolesRequest(Guid[] RoleIds);
