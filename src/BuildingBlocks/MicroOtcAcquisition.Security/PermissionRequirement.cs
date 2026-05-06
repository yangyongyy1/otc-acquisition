using Microsoft.AspNetCore.Authorization;

namespace MicroOtcAcquisition.Security;

public sealed class PermissionRequirement(string permission) : IAuthorizationRequirement
{
    public string Permission { get; } = permission;
}
