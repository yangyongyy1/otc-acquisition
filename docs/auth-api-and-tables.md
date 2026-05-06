# Auth 服务接口与表结构

本文记录 Auth 服务当前阶段已实现的登录、后台用户管理、角色权限管理接口和相关表。

## 框架选型

当前认证基础：

```text
ASP.NET Core Identity PasswordHasherV3
JWT Bearer
Refresh Token
```

后续计划：

```text
OpenIddict
OAuth2
OpenID Connect
统一授权服务器
```

## 表结构

### auth.auth_users

用户表，同时支持平台用户和商户用户。

关键字段：

```text
Id
UserType              Platform / Merchant
MerchantId            商户用户所属商户，平台用户为空
UserName
NormalizedUserName
DisplayName
Email
NormalizedEmail
PhoneNumber
PasswordHash
PasswordHashAlgorithm
SecurityStamp
Status                Pending / Active / Locked / Disabled
AccessFailedCount
LockoutEndUtc
LastLoginAtUtc
CreatedAtUtc
UpdatedAtUtc
```

### auth.auth_roles

角色表。

关键字段：

```text
Id
Scope                 Platform / Merchant
MerchantId            商户角色所属商户，平台角色为空
Code
Name
Description
IsSystem
IsEnabled
CreatedAtUtc
UpdatedAtUtc
```

### auth.auth_permissions

权限点表。

关键字段：

```text
Id
Code
Name
Module
Description
IsEnabled
CreatedAtUtc
UpdatedAtUtc
```

### auth.auth_user_roles

用户角色关联表。

```text
UserId
RoleId
CreatedAtUtc
```

### auth.auth_role_permissions

角色权限关联表。

```text
RoleId
PermissionId
CreatedAtUtc
```

### auth.auth_refresh_tokens

刷新令牌表。

```text
Id
UserId
TokenHash
ExpiresAtUtc
RevokedAtUtc
CreatedAtUtc
```

Refresh Token 只保存哈希，不保存明文。

## 种子数据

默认平台管理员：

```text
用户名：admin
密码：Admin@123456
角色：SUPER_ADMIN
```

默认角色：

```text
SUPER_ADMIN
```

默认权限：

```text
platform.users.manage
platform.roles.manage
platform.permissions.manage
platform.merchants.manage
```

## 接口

### POST /auth/login

登录接口，返回 Access Token 和 Refresh Token。

请求：

```json
{
  "userName": "admin",
  "password": "Admin@123456"
}
```

响应：

```json
{
  "accessToken": "...",
  "accessTokenExpiresAtUtc": "2026-04-29T10:00:00Z",
  "refreshToken": "...",
  "refreshTokenExpiresAtUtc": "2026-05-06T09:00:00Z",
  "user": {
    "id": "...",
    "userName": "admin",
    "displayName": "System Administrator",
    "userType": "Platform",
    "merchantId": null,
    "status": "Active",
    "roles": ["SUPER_ADMIN"],
    "permissions": [
      "platform.users.manage",
      "platform.roles.manage",
      "platform.permissions.manage",
      "platform.merchants.manage"
    ]
  }
}
```

### POST /auth/refresh

刷新 Access Token。

请求：

```json
{
  "refreshToken": "..."
}
```

旧 Refresh Token 会被撤销，并签发新的 Refresh Token。

### GET /admin/auth/users

查询平台后台用户。

认证：

```text
Bearer Token
```

### POST /admin/auth/users

新增平台后台用户。

认证：

```text
Bearer Token
```

请求：

```json
{
  "userName": "ops",
  "password": "Ops@123456",
  "displayName": "Ops User",
  "email": "ops@micro-otc.local",
  "phoneNumber": null,
  "roleIds": ["..."]
}
```

### POST /admin/auth/users/{userId}/roles

给用户重新分配角色。

请求：

```json
{
  "roleIds": ["..."]
}
```

### GET /admin/auth/roles

查询角色。

### POST /admin/auth/roles

新增角色。

请求：

```json
{
  "code": "OPERATOR",
  "name": "Operator",
  "description": "Platform operator",
  "scope": "Platform",
  "merchantId": null
}
```

### POST /admin/auth/roles/{roleId}/permissions

给角色重新分配权限。

请求：

```json
{
  "permissionIds": ["..."]
}
```

### GET /admin/auth/permissions

查询权限点。

### POST /admin/auth/permissions

新增权限点。

请求：

```json
{
  "code": "platform.orders.manage",
  "name": "Manage orders",
  "module": "Payment",
  "description": "Manage acquiring orders"
}
```

## 当前限制

当前阶段只完成基础 RBAC 接口，尚未实现：

```text
权限策略校验
菜单表
部门/组织
审计日志
密码修改
忘记密码
MFA
OpenIddict 授权服务器
Gateway 统一鉴权
```
