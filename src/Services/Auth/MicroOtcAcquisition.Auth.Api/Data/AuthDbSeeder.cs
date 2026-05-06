using MicroOtcAcquisition.Auth.Api.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MicroOtcAcquisition.Auth.Api.Data;

public static class AuthDbSeeder
{
    public static async Task SeedAsync(
        AuthDbContext dbContext,
        IPasswordHasher<AuthUser> passwordHasher,
        IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        var adminOptions = configuration.GetSection("Auth:SeedAdmin");
        var userName = adminOptions["UserName"] ?? "admin";
        var password = adminOptions["Password"] ?? "Admin@123456";
        var email = adminOptions["Email"] ?? "admin@micro-otc.local";
        var displayName = adminOptions["DisplayName"] ?? "System Administrator";

        var normalizedUserName = Normalize(userName);
        var now = DateTimeOffset.UtcNow;
        var existingAdmin = await dbContext.Users
            .SingleOrDefaultAsync(user => user.NormalizedUserName == normalizedUserName, cancellationToken);

        var permissions = new[]
        {
            new AuthPermission { Code = "platform.users.manage", Name = "Manage platform users", Module = "Auth", Description = "Create and manage platform backend users" },
            new AuthPermission { Code = "platform.roles.manage", Name = "Manage roles", Module = "Auth", Description = "Create roles and assign permissions" },
            new AuthPermission { Code = "platform.permissions.manage", Name = "Manage permissions", Module = "Auth", Description = "Create and query permissions" },
            new AuthPermission { Code = "platform.merchants.manage", Name = "Manage merchants", Module = "Merchant", Description = "Create and manage merchants" }
        };

        foreach (var permission in permissions)
        {
            await dbContext.Database.ExecuteSqlInterpolatedAsync($"""
                insert into auth.auth_permissions ("Id", "Code", "Name", "Module", "Description", "IsEnabled", "CreatedAtUtc", "UpdatedAtUtc")
                values ({Guid.CreateVersion7()}, {permission.Code}, {permission.Name}, {permission.Module}, {permission.Description}, true, {now}, {now})
                on conflict ("Code") do nothing;
                """, cancellationToken);
        }

        await dbContext.Database.ExecuteSqlInterpolatedAsync($"""
            insert into auth.auth_roles ("Id", "Scope", "MerchantId", "Code", "Name", "Description", "IsSystem", "IsEnabled", "CreatedAtUtc", "UpdatedAtUtc")
            select {Guid.CreateVersion7()}, {"Platform"}, {null}, {"SUPER_ADMIN"}, {"Super Administrator"}, {"Built-in platform super administrator role"}, true, true, {now}, {now}
            where not exists (
                select 1
                from auth.auth_roles
                where "Scope" = {"Platform"} and "MerchantId" is null and "Code" = {"SUPER_ADMIN"}
            );
            """, cancellationToken);

        var superAdminRole = await dbContext.Roles
            .Where(role => role.Scope == AuthUserType.Platform && role.Code == "SUPER_ADMIN")
            .OrderBy(role => role.CreatedAtUtc)
            .FirstAsync(cancellationToken);

        var permissionIds = await dbContext.Permissions
            .Where(permission => permissions.Select(item => item.Code).Contains(permission.Code))
            .Select(permission => permission.Id)
            .ToArrayAsync(cancellationToken);

        foreach (var permissionId in permissionIds)
        {
            await dbContext.Database.ExecuteSqlInterpolatedAsync($"""
                insert into auth.auth_role_permissions ("RoleId", "PermissionId", "CreatedAtUtc")
                values ({superAdminRole.Id}, {permissionId}, {now})
                on conflict ("RoleId", "PermissionId") do nothing;
                """, cancellationToken);
        }

        if (existingAdmin is null)
        {
            existingAdmin = new AuthUser
            {
                UserType = AuthUserType.Platform,
                UserName = userName,
                NormalizedUserName = normalizedUserName,
                DisplayName = displayName,
                Email = email,
                NormalizedEmail = Normalize(email),
                Status = AuthUserStatus.Active,
                PasswordHashAlgorithm = "ASP.NET Core Identity PasswordHasherV3"
            };

            existingAdmin.PasswordHash = passwordHasher.HashPassword(existingAdmin, password);
            dbContext.Users.Add(existingAdmin);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        await dbContext.Database.ExecuteSqlInterpolatedAsync($"""
            insert into auth.auth_user_roles ("UserId", "RoleId", "CreatedAtUtc")
            values ({existingAdmin.Id}, {superAdminRole.Id}, {now})
            on conflict ("UserId", "RoleId") do nothing;
            """, cancellationToken);
    }

    private static string Normalize(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
