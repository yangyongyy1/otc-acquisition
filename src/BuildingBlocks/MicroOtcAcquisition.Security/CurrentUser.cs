using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace MicroOtcAcquisition.Security;

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public Guid? UserId => TryGetGuid(Principal?.FindFirstValue(JwtRegisteredClaimNames.Sub));

    public string? UserName => Principal?.FindFirstValue(JwtRegisteredClaimNames.UniqueName)
        ?? Principal?.FindFirstValue(ClaimTypes.Name);

    public string? UserType => Principal?.FindFirstValue(ClaimNames.UserType);

    public Guid? MerchantId => TryGetGuid(Principal?.FindFirstValue(ClaimNames.MerchantId));

    public IReadOnlyCollection<string> Roles =>
        Principal?.FindAll(ClaimTypes.Role).Select(claim => claim.Value).Distinct().ToArray() ?? [];

    public IReadOnlyCollection<string> Permissions =>
        Principal?.FindAll(ClaimNames.Permission).Select(claim => claim.Value).Distinct().ToArray() ?? [];

    public bool HasPermission(string permission) =>
        Permissions.Contains(permission, StringComparer.OrdinalIgnoreCase);

    private static Guid? TryGetGuid(string? value)
    {
        return Guid.TryParse(value, out var parsed) ? parsed : null;
    }
}
