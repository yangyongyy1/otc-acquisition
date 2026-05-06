using MicroOtcAcquisition.Auth.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MicroOtcAcquisition.Auth.Api.Data;

public sealed class AuthDbContext(DbContextOptions<AuthDbContext> options) : DbContext(options)
{
    public DbSet<AuthUser> Users => Set<AuthUser>();
    public DbSet<AuthRole> Roles => Set<AuthRole>();
    public DbSet<AuthPermission> Permissions => Set<AuthPermission>();
    public DbSet<AuthUserRole> UserRoles => Set<AuthUserRole>();
    public DbSet<AuthRolePermission> RolePermissions => Set<AuthRolePermission>();
    public DbSet<AuthRefreshToken> RefreshTokens => Set<AuthRefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("auth");

        var userTypeConverter = new EnumToStringConverter<AuthUserType>();
        var statusConverter = new EnumToStringConverter<AuthUserStatus>();

        modelBuilder.Entity<AuthUser>(entity =>
        {
            entity.ToTable("auth_users");

            entity.HasKey(user => user.Id);

            entity.Property(user => user.UserType)
                .HasConversion(userTypeConverter)
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(user => user.UserName)
                .HasMaxLength(64)
                .IsRequired();

            entity.Property(user => user.NormalizedUserName)
                .HasMaxLength(64)
                .IsRequired();

            entity.Property(user => user.DisplayName)
                .HasMaxLength(128)
                .IsRequired();

            entity.Property(user => user.Email)
                .HasMaxLength(256);

            entity.Property(user => user.NormalizedEmail)
                .HasMaxLength(256);

            entity.Property(user => user.PhoneNumber)
                .HasMaxLength(32);

            entity.Property(user => user.PasswordHash)
                .HasMaxLength(512)
                .IsRequired();

            entity.Property(user => user.PasswordHashAlgorithm)
                .HasMaxLength(64)
                .IsRequired();

            entity.Property(user => user.SecurityStamp)
                .HasMaxLength(64)
                .IsRequired();

            entity.Property(user => user.Status)
                .HasConversion(statusConverter)
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(user => user.CreatedAtUtc)
                .IsRequired();

            entity.Property(user => user.UpdatedAtUtc)
                .IsRequired();

            entity.HasIndex(user => user.NormalizedUserName)
                .IsUnique()
                .HasDatabaseName("ux_auth_users_normalized_username");

            entity.HasIndex(user => user.NormalizedEmail)
                .HasDatabaseName("ix_auth_users_normalized_email");

            entity.HasIndex(user => new { user.UserType, user.MerchantId, user.Status })
                .HasDatabaseName("ix_auth_users_type_merchant_status");
        });

        modelBuilder.Entity<AuthRole>(entity =>
        {
            entity.ToTable("auth_roles");

            entity.HasKey(role => role.Id);

            entity.Property(role => role.Scope)
                .HasConversion(userTypeConverter)
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(role => role.Code)
                .HasMaxLength(64)
                .IsRequired();

            entity.Property(role => role.Name)
                .HasMaxLength(128)
                .IsRequired();

            entity.Property(role => role.Description)
                .HasMaxLength(512);

            entity.HasIndex(role => new { role.Scope, role.MerchantId, role.Code })
                .IsUnique()
                .HasDatabaseName("ux_auth_roles_scope_merchant_code");
        });

        modelBuilder.Entity<AuthPermission>(entity =>
        {
            entity.ToTable("auth_permissions");

            entity.HasKey(permission => permission.Id);

            entity.Property(permission => permission.Code)
                .HasMaxLength(128)
                .IsRequired();

            entity.Property(permission => permission.Name)
                .HasMaxLength(128)
                .IsRequired();

            entity.Property(permission => permission.Module)
                .HasMaxLength(64)
                .IsRequired();

            entity.Property(permission => permission.Description)
                .HasMaxLength(512);

            entity.HasIndex(permission => permission.Code)
                .IsUnique()
                .HasDatabaseName("ux_auth_permissions_code");
        });

        modelBuilder.Entity<AuthUserRole>(entity =>
        {
            entity.ToTable("auth_user_roles");

            entity.HasKey(userRole => new { userRole.UserId, userRole.RoleId });

            entity.HasIndex(userRole => userRole.RoleId)
                .HasDatabaseName("ix_auth_user_roles_role_id");
        });

        modelBuilder.Entity<AuthRolePermission>(entity =>
        {
            entity.ToTable("auth_role_permissions");

            entity.HasKey(rolePermission => new { rolePermission.RoleId, rolePermission.PermissionId });

            entity.HasIndex(rolePermission => rolePermission.PermissionId)
                .HasDatabaseName("ix_auth_role_permissions_permission_id");
        });

        modelBuilder.Entity<AuthRefreshToken>(entity =>
        {
            entity.ToTable("auth_refresh_tokens");

            entity.HasKey(refreshToken => refreshToken.Id);

            entity.Property(refreshToken => refreshToken.TokenHash)
                .HasMaxLength(128)
                .IsRequired();

            entity.HasIndex(refreshToken => refreshToken.TokenHash)
                .IsUnique()
                .HasDatabaseName("ux_auth_refresh_tokens_token_hash");

            entity.HasIndex(refreshToken => new { refreshToken.UserId, refreshToken.ExpiresAtUtc })
                .HasDatabaseName("ix_auth_refresh_tokens_user_expires");
        });
    }
}
