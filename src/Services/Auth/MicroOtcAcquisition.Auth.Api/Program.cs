using MicroOtcAcquisition.Auth.Api.Data;
using MicroOtcAcquisition.Auth.Api.Contracts;
using MicroOtcAcquisition.Auth.Api.Domain;
using MicroOtcAcquisition.Auth.Api.Security;
using MicroOtcAcquisition.Contracts;
using MicroOtcAcquisition.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddDbContext<AuthDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("otc")
        ?? "Host=localhost;Port=5432;Database=otc;Username=postgres;Password=postgres";

    options.UseNpgsql(connectionString);
});
builder.Services.AddScoped<IPasswordHasher<AuthUser>, PasswordHasher<AuthUser>>();
builder.Services.AddSingleton<JwtTokenService>();
builder.Services.AddMicroOtcJwtAuthentication(builder.Configuration);
builder.Services.AddMicroOtcAuthorization();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapDefaultEndpoints();

var serviceName = builder.Configuration["ServiceName"] ?? builder.Environment.ApplicationName;

app.MapGet("/", () => Results.Redirect("/service-info"));
app.MapGet("/service-info", () => ServiceInfo.Create(serviceName, "Identity and access service"));
app.MapGet("/auth/schema", async (AuthDbContext dbContext) =>
{
    var canConnect = await dbContext.Database.CanConnectAsync();
    var usersTable = dbContext.Model.FindEntityType(typeof(MicroOtcAcquisition.Auth.Api.Domain.AuthUser))?.GetTableName();

    return Results.Ok(new
    {
        canConnect,
        schema = "auth",
        usersTable
    });
});

app.MapPost("/auth/login", async (
    LoginRequest request,
    AuthDbContext dbContext,
    IPasswordHasher<AuthUser> passwordHasher,
    JwtTokenService tokenService) =>
{
    var normalizedUserName = Normalize(request.UserName);
    var user = await dbContext.Users.SingleOrDefaultAsync(item => item.NormalizedUserName == normalizedUserName);

    if (user is null || user.Status is AuthUserStatus.Disabled)
    {
        return Results.Unauthorized();
    }

    if (user.LockoutEndUtc.HasValue && user.LockoutEndUtc.Value > DateTimeOffset.UtcNow)
    {
        return Results.Problem("User is locked.", statusCode: StatusCodes.Status423Locked);
    }

    var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
    if (verification == PasswordVerificationResult.Failed)
    {
        user.AccessFailedCount++;
        if (user.AccessFailedCount >= 5)
        {
            user.Status = AuthUserStatus.Locked;
            user.LockoutEndUtc = DateTimeOffset.UtcNow.AddMinutes(30);
        }

        user.UpdatedAtUtc = DateTimeOffset.UtcNow;
        await dbContext.SaveChangesAsync();
        return Results.Unauthorized();
    }

    var (roles, permissions) = await LoadUserAccessAsync(dbContext, user.Id);
    var refreshToken = tokenService.CreateRefreshToken();
    var refreshTokenDays = int.TryParse(app.Configuration["Auth:Jwt:RefreshTokenDays"], out var configuredRefreshTokenDays)
        ? configuredRefreshTokenDays
        : 7;
    var now = DateTimeOffset.UtcNow;

    await dbContext.Database.ExecuteSqlInterpolatedAsync($"""
        insert into auth.auth_refresh_tokens ("Id", "UserId", "TokenHash", "ExpiresAtUtc", "RevokedAtUtc", "CreatedAtUtc")
        values ({Guid.CreateVersion7()}, {user.Id}, {JwtTokenService.HashRefreshToken(refreshToken)}, {now.AddDays(refreshTokenDays)}, {null}, {now});
        """);
    await dbContext.Database.ExecuteSqlInterpolatedAsync($"""
        update auth.auth_users
        set "AccessFailedCount" = 0,
            "LockoutEndUtc" = null,
            "LastLoginAtUtc" = {now},
            "UpdatedAtUtc" = {now}
        where "Id" = {user.Id};
        """);

    return Results.Ok(tokenService.CreateTokenResponse(user, roles, permissions, refreshToken));
});

app.MapPost("/auth/refresh", async (
    RefreshTokenRequest request,
    AuthDbContext dbContext,
    JwtTokenService tokenService) =>
{
    var tokenHash = JwtTokenService.HashRefreshToken(request.RefreshToken);
    var storedToken = await dbContext.RefreshTokens.SingleOrDefaultAsync(item => item.TokenHash == tokenHash);

    if (storedToken is null || storedToken.RevokedAtUtc.HasValue || storedToken.ExpiresAtUtc <= DateTimeOffset.UtcNow)
    {
        return Results.Unauthorized();
    }

    var user = await dbContext.Users.FindAsync(storedToken.UserId);
    if (user is null || user.Status is not AuthUserStatus.Active)
    {
        return Results.Unauthorized();
    }

    storedToken.RevokedAtUtc = DateTimeOffset.UtcNow;
    var newRefreshToken = tokenService.CreateRefreshToken();
    var refreshTokenDays = int.TryParse(app.Configuration["Auth:Jwt:RefreshTokenDays"], out var configuredRefreshTokenDays)
        ? configuredRefreshTokenDays
        : 7;

    dbContext.RefreshTokens.Add(new AuthRefreshToken
    {
        UserId = user.Id,
        TokenHash = JwtTokenService.HashRefreshToken(newRefreshToken),
        ExpiresAtUtc = DateTimeOffset.UtcNow.AddDays(refreshTokenDays)
    });

    var (roles, permissions) = await LoadUserAccessAsync(dbContext, user.Id);
    await dbContext.SaveChangesAsync();

    return Results.Ok(tokenService.CreateTokenResponse(user, roles, permissions, newRefreshToken));
});

var admin = app.MapGroup("/admin/auth").RequireAuthorization();

admin.MapGet("/users", async (AuthDbContext dbContext) =>
{
    var users = await dbContext.Users
        .Where(user => user.UserType == AuthUserType.Platform)
        .OrderBy(user => user.UserName)
        .Select(user => new
        {
            User = user,
            Roles = dbContext.UserRoles
                .Where(userRole => userRole.UserId == user.Id)
                .Join(dbContext.Roles, userRole => userRole.RoleId, role => role.Id, (_, role) => role.Code)
                .ToArray()
        })
        .ToListAsync();

    return Results.Ok(users.Select(item => ToUserSummary(item.User, item.Roles)));
});

admin.MapPost("/users", async (
    CreatePlatformUserRequest request,
    AuthDbContext dbContext,
    IPasswordHasher<AuthUser> passwordHasher) =>
{
    var normalizedUserName = Normalize(request.UserName);
    if (await dbContext.Users.AnyAsync(user => user.NormalizedUserName == normalizedUserName))
    {
        return Results.Conflict(new { message = "User name already exists." });
    }

    var user = new AuthUser
    {
        UserType = AuthUserType.Platform,
        UserName = request.UserName.Trim(),
        NormalizedUserName = normalizedUserName,
        DisplayName = request.DisplayName.Trim(),
        Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
        NormalizedEmail = string.IsNullOrWhiteSpace(request.Email) ? null : Normalize(request.Email),
        PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim(),
        Status = AuthUserStatus.Active,
        PasswordHashAlgorithm = "ASP.NET Core Identity PasswordHasherV3"
    };

    user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
    dbContext.Users.Add(user);

    var roleIds = request.RoleIds?.Distinct().ToArray() ?? [];
    foreach (var roleId in roleIds)
    {
        dbContext.UserRoles.Add(new AuthUserRole { UserId = user.Id, RoleId = roleId });
    }

    await dbContext.SaveChangesAsync();
    var assignedRoleCodes = await dbContext.Roles
        .Where(role => roleIds.Contains(role.Id))
        .Select(role => role.Code)
        .OrderBy(role => role)
        .ToArrayAsync();

    return Results.Created($"/admin/auth/users/{user.Id}", ToUserSummary(user, assignedRoleCodes));
});

admin.MapPost("/users/{userId:guid}/roles", async (
    Guid userId,
    AssignUserRolesRequest request,
    AuthDbContext dbContext) =>
{
    var user = await dbContext.Users.FindAsync(userId);
    if (user is null)
    {
        return Results.NotFound();
    }

    var current = dbContext.UserRoles.Where(item => item.UserId == userId);
    dbContext.UserRoles.RemoveRange(current);

    foreach (var roleId in request.RoleIds.Distinct())
    {
        dbContext.UserRoles.Add(new AuthUserRole { UserId = userId, RoleId = roleId });
    }

    await dbContext.SaveChangesAsync();
    return Results.NoContent();
});

admin.MapGet("/roles", async (AuthDbContext dbContext) =>
{
    var roles = await dbContext.Roles
        .OrderBy(role => role.Scope)
        .ThenBy(role => role.Code)
        .Select(role => new
        {
            Role = role,
            Permissions = dbContext.RolePermissions
                .Where(rolePermission => rolePermission.RoleId == role.Id)
                .Join(dbContext.Permissions, rolePermission => rolePermission.PermissionId, permission => permission.Id, (_, permission) => permission.Code)
                .ToArray()
        })
        .ToListAsync();

    return Results.Ok(roles.Select(item => new RoleSummary(
        item.Role.Id,
        item.Role.Code,
        item.Role.Name,
        item.Role.Scope,
        item.Role.MerchantId,
        item.Role.IsSystem,
        item.Role.IsEnabled,
        item.Permissions)));
});

admin.MapPost("/roles", async (CreateRoleRequest request, AuthDbContext dbContext) =>
{
    var code = Normalize(request.Code);
    var exists = await dbContext.Roles.AnyAsync(role =>
        role.Scope == request.Scope &&
        role.MerchantId == request.MerchantId &&
        role.Code == code);

    if (exists)
    {
        return Results.Conflict(new { message = "Role code already exists in this scope." });
    }

    var now = DateTimeOffset.UtcNow;
    var role = new AuthRole
    {
        Scope = request.Scope,
        MerchantId = request.MerchantId,
        Code = code,
        Name = request.Name.Trim(),
        Description = request.Description?.Trim(),
        IsSystem = false,
        IsEnabled = true,
        CreatedAtUtc = now,
        UpdatedAtUtc = now
    };

    dbContext.Roles.Add(role);
    await dbContext.SaveChangesAsync();

    return Results.Created($"/admin/auth/roles/{role.Id}", new RoleSummary(role.Id, role.Code, role.Name, role.Scope, role.MerchantId, role.IsSystem, role.IsEnabled, []));
});

admin.MapPost("/roles/{roleId:guid}/permissions", async (
    Guid roleId,
    AssignRolePermissionsRequest request,
    AuthDbContext dbContext) =>
{
    if (!await dbContext.Roles.AnyAsync(role => role.Id == roleId))
    {
        return Results.NotFound();
    }

    dbContext.RolePermissions.RemoveRange(dbContext.RolePermissions.Where(item => item.RoleId == roleId));

    foreach (var permissionId in request.PermissionIds.Distinct())
    {
        dbContext.RolePermissions.Add(new AuthRolePermission { RoleId = roleId, PermissionId = permissionId });
    }

    await dbContext.SaveChangesAsync();
    return Results.NoContent();
});

admin.MapGet("/permissions", async (AuthDbContext dbContext) =>
{
    var permissions = await dbContext.Permissions
        .OrderBy(permission => permission.Module)
        .ThenBy(permission => permission.Code)
        .Select(permission => new PermissionSummary(permission.Id, permission.Code, permission.Name, permission.Module, permission.IsEnabled))
        .ToListAsync();

    return Results.Ok(permissions);
});

admin.MapPost("/permissions", async (CreatePermissionRequest request, AuthDbContext dbContext) =>
{
    var code = Normalize(request.Code).Replace(' ', '.');
    if (await dbContext.Permissions.AnyAsync(permission => permission.Code == code))
    {
        return Results.Conflict(new { message = "Permission code already exists." });
    }

    var now = DateTimeOffset.UtcNow;
    var permission = new AuthPermission
    {
        Code = code,
        Name = request.Name.Trim(),
        Module = request.Module.Trim(),
        Description = request.Description?.Trim(),
        IsEnabled = true,
        CreatedAtUtc = now,
        UpdatedAtUtc = now
    };

    dbContext.Permissions.Add(permission);
    await dbContext.SaveChangesAsync();

    return Results.Created($"/admin/auth/permissions/{permission.Id}", new PermissionSummary(permission.Id, permission.Code, permission.Name, permission.Module, permission.IsEnabled));
});

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
    var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AuthUser>>();

    await AuthDbSchemaInitializer.EnsureSchemaAsync(dbContext);
    await AuthDbSeeder.SeedAsync(dbContext, passwordHasher, app.Configuration);
}

app.Run();

static string Normalize(string value)
{
    return value.Trim().ToUpperInvariant();
}

static UserSummary ToUserSummary(AuthUser user, string[] roles)
{
    return new UserSummary(
        user.Id,
        user.UserName,
        user.DisplayName,
        user.UserType,
        user.MerchantId,
        user.Email,
        user.PhoneNumber,
        user.Status.ToString(),
        roles,
        user.CreatedAtUtc);
}

static async Task<(string[] Roles, string[] Permissions)> LoadUserAccessAsync(AuthDbContext dbContext, Guid userId)
{
    var roles = await dbContext.UserRoles
        .Where(userRole => userRole.UserId == userId)
        .Join(dbContext.Roles.Where(role => role.IsEnabled), userRole => userRole.RoleId, role => role.Id, (_, role) => role)
        .ToListAsync();

    var roleIds = roles.Select(role => role.Id).ToArray();
    var permissions = await dbContext.RolePermissions
        .Where(rolePermission => roleIds.Contains(rolePermission.RoleId))
        .Join(dbContext.Permissions.Where(permission => permission.IsEnabled), rolePermission => rolePermission.PermissionId, permission => permission.Id, (_, permission) => permission.Code)
        .Distinct()
        .OrderBy(permission => permission)
        .ToArrayAsync();

    return (roles.Select(role => role.Code).OrderBy(role => role).ToArray(), permissions);
}
