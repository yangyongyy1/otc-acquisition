using Microsoft.EntityFrameworkCore;

namespace MicroOtcAcquisition.Auth.Api.Data;

public static class AuthDbSchemaInitializer
{
    public static async Task EnsureSchemaAsync(AuthDbContext dbContext)
    {
        string[] statements =
        [
            """create schema if not exists auth;""",
            CleanupOrphanedTableType("auth_users"),
            CleanupOrphanedTableType("auth_roles"),
            CleanupOrphanedTableType("auth_permissions"),
            CleanupOrphanedTableType("auth_user_roles"),
            CleanupOrphanedTableType("auth_role_permissions"),
            CleanupOrphanedTableType("auth_refresh_tokens"),
            """
            create table if not exists auth.auth_users (
                "Id" uuid primary key,
                "UserType" character varying(32) not null,
                "MerchantId" uuid null,
                "UserName" character varying(64) not null,
                "NormalizedUserName" character varying(64) not null,
                "DisplayName" character varying(128) not null,
                "Email" character varying(256) null,
                "NormalizedEmail" character varying(256) null,
                "PhoneNumber" character varying(32) null,
                "PasswordHash" character varying(512) not null,
                "PasswordHashAlgorithm" character varying(64) not null,
                "SecurityStamp" character varying(64) not null,
                "Status" character varying(32) not null,
                "AccessFailedCount" integer not null,
                "LockoutEndUtc" timestamp with time zone null,
                "LastLoginAtUtc" timestamp with time zone null,
                "CreatedAtUtc" timestamp with time zone not null,
                "UpdatedAtUtc" timestamp with time zone not null
            );
            """,
            """create unique index if not exists ux_auth_users_normalized_username on auth.auth_users ("NormalizedUserName");""",
            """create index if not exists ix_auth_users_normalized_email on auth.auth_users ("NormalizedEmail");""",
            """create index if not exists ix_auth_users_type_merchant_status on auth.auth_users ("UserType", "MerchantId", "Status");""",
            """
            create table if not exists auth.auth_roles (
                "Id" uuid primary key,
                "Scope" character varying(32) not null,
                "MerchantId" uuid null,
                "Code" character varying(64) not null,
                "Name" character varying(128) not null,
                "Description" character varying(512) null,
                "IsSystem" boolean not null,
                "IsEnabled" boolean not null,
                "CreatedAtUtc" timestamp with time zone not null,
                "UpdatedAtUtc" timestamp with time zone not null
            );
            """,
            """create unique index if not exists ux_auth_roles_scope_merchant_code on auth.auth_roles ("Scope", "MerchantId", "Code");""",
            """
            create table if not exists auth.auth_permissions (
                "Id" uuid primary key,
                "Code" character varying(128) not null,
                "Name" character varying(128) not null,
                "Module" character varying(64) not null,
                "Description" character varying(512) null,
                "IsEnabled" boolean not null,
                "CreatedAtUtc" timestamp with time zone not null,
                "UpdatedAtUtc" timestamp with time zone not null
            );
            """,
            """create unique index if not exists ux_auth_permissions_code on auth.auth_permissions ("Code");""",
            """
            create table if not exists auth.auth_user_roles (
                "UserId" uuid not null,
                "RoleId" uuid not null,
                "CreatedAtUtc" timestamp with time zone not null,
                constraint pk_auth_user_roles primary key ("UserId", "RoleId")
            );
            """,
            """create index if not exists ix_auth_user_roles_role_id on auth.auth_user_roles ("RoleId");""",
            """
            create table if not exists auth.auth_role_permissions (
                "RoleId" uuid not null,
                "PermissionId" uuid not null,
                "CreatedAtUtc" timestamp with time zone not null,
                constraint pk_auth_role_permissions primary key ("RoleId", "PermissionId")
            );
            """,
            """create index if not exists ix_auth_role_permissions_permission_id on auth.auth_role_permissions ("PermissionId");""",
            """
            create table if not exists auth.auth_refresh_tokens (
                "Id" uuid primary key,
                "UserId" uuid not null,
                "TokenHash" character varying(128) not null,
                "ExpiresAtUtc" timestamp with time zone not null,
                "RevokedAtUtc" timestamp with time zone null,
                "CreatedAtUtc" timestamp with time zone not null
            );
            """,
            """create unique index if not exists ux_auth_refresh_tokens_token_hash on auth.auth_refresh_tokens ("TokenHash");""",
            """create index if not exists ix_auth_refresh_tokens_user_expires on auth.auth_refresh_tokens ("UserId", "ExpiresAtUtc");"""
        ];

        foreach (var statement in statements)
        {
            await dbContext.Database.ExecuteSqlRawAsync(statement);
        }
    }

    private static string CleanupOrphanedTableType(string tableName) =>
        $$"""
        do $$
        begin
            if to_regclass('auth.{{tableName}}') is null
                and exists (
                    select 1
                    from pg_type t
                    join pg_namespace n on n.oid = t.typnamespace
                    where n.nspname = 'auth' and t.typname = '{{tableName}}'
                ) then
                execute 'drop type auth.{{tableName}} cascade';
            end if;
        end $$;
        """;
}
