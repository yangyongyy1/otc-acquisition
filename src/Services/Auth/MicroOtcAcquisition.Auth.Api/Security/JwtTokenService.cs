using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using MicroOtcAcquisition.Auth.Api.Contracts;
using MicroOtcAcquisition.Auth.Api.Domain;
using MicroOtcAcquisition.Security;
using Microsoft.IdentityModel.Tokens;

namespace MicroOtcAcquisition.Auth.Api.Security;

public sealed class JwtTokenService(IConfiguration configuration)
{
    public AuthTokenResponse CreateTokenResponse(
        AuthUser user,
        string[] roles,
        string[] permissions,
        string refreshToken)
    {
        var now = DateTimeOffset.UtcNow;
        var accessTokenMinutes = int.TryParse(configuration["Auth:Jwt:AccessTokenMinutes"], out var configuredAccessTokenMinutes)
            ? configuredAccessTokenMinutes
            : 60;
        var refreshTokenDays = int.TryParse(configuration["Auth:Jwt:RefreshTokenDays"], out var configuredRefreshTokenDays)
            ? configuredRefreshTokenDays
            : 7;
        var accessTokenExpiresAt = now.AddMinutes(accessTokenMinutes);
        var refreshTokenExpiresAt = now.AddDays(refreshTokenDays);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(GetSigningKey()));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, user.UserName),
            new(ClaimNames.UserType, user.UserType.ToString()),
            new(ClaimNames.SecurityStamp, user.SecurityStamp)
        };

        if (user.MerchantId.HasValue)
        {
            claims.Add(new Claim(ClaimNames.MerchantId, user.MerchantId.Value.ToString()));
        }

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        claims.AddRange(permissions.Select(permission => new Claim(ClaimNames.Permission, permission)));

        var token = new JwtSecurityToken(
            issuer: configuration["Auth:Jwt:Issuer"] ?? "micro-otc-auth",
            audience: configuration["Auth:Jwt:Audience"] ?? "micro-otc",
            claims: claims,
            notBefore: now.UtcDateTime,
            expires: accessTokenExpiresAt.UtcDateTime,
            signingCredentials: credentials);

        return new AuthTokenResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            accessTokenExpiresAt,
            refreshToken,
            refreshTokenExpiresAt,
            new AuthUserProfile(
                user.Id,
                user.UserName,
                user.DisplayName,
                user.UserType,
                user.MerchantId,
                user.Status.ToString(),
                roles,
                permissions));
    }

    public string CreateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }

    public static string HashRefreshToken(string refreshToken)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken));
        return Convert.ToHexString(hash);
    }

    public TokenValidationParameters CreateValidationParameters()
    {
        return new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = configuration["Auth:Jwt:Issuer"] ?? "micro-otc-auth",
            ValidateAudience = true,
            ValidAudience = configuration["Auth:Jwt:Audience"] ?? "micro-otc",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(GetSigningKey())),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    }

    private string GetSigningKey()
    {
        var key = configuration["Auth:Jwt:SigningKey"];
        if (string.IsNullOrWhiteSpace(key) || key.Length < 32)
        {
            throw new InvalidOperationException("Auth:Jwt:SigningKey must be at least 32 characters.");
        }

        return key;
    }
}
