# 开发进度

本文记录 `otc-acquisition` 到当前阶段已经完成的微服务体系建设，以及下一步计划。

## 当前阶段定位

项目当前处于：

```text
基础微服务骨架 + Auth 认证服务第一版 + Gateway 鉴权入口 + 后台管理端雏形
```

也就是说，系统的基础设施、服务拆分和认证主线已经成型，但核心 OTC 收单业务闭环还没有完全展开。

## 已完成

### 1. 微服务拆分

已创建以下后端服务：

```text
Gateway
Auth
Merchant
Customer
Channel
Onboarding
Account
Ledger
Payment
Pricing
Routing
Settlement
Callback
Notification
```

每个服务当前都具备基础端点：

```text
/
/service-info
/health
/alive
```

### 2. Aspire 本地编排

`MicroOtcAcquisition.AppHost` 已经统一编排：

```text
14 个后端服务
admin-portal
merchant-portal
PostgreSQL
Redis
RabbitMQ
```

基础设施依赖关系已经接入：

```text
Auth -> PostgreSQL / Redis
Gateway -> Redis
Routing -> PostgreSQL / Redis
Payment -> PostgreSQL / Redis / RabbitMQ
Ledger -> PostgreSQL / RabbitMQ
Settlement -> PostgreSQL / RabbitMQ
Callback -> PostgreSQL / RabbitMQ
Notification -> PostgreSQL / RabbitMQ
```

### 3. ServiceDefaults

所有服务共享 `MicroOtcAcquisition.ServiceDefaults`，已接入：

```text
健康检查
服务发现
OpenTelemetry
HttpClient 标准韧性处理
HttpClient 服务发现
```

这为后续服务间同步调用打好了基础。

### 4. Gateway 网关

Gateway 已接入 YARP Reverse Proxy。

当前路由：

```text
/auth/**             -> Auth
/admin/auth/**       -> Auth
/admin/merchants/**  -> Merchant
```

并且已经接入公共 Security BuildingBlock：

```text
/auth/**             允许匿名访问，用于登录和刷新 token
/admin/auth/**       需要 Bearer Token
/admin/merchants/**  需要 Bearer Token
```

### 5. Auth 认证服务

Auth 服务已经完成第一版认证与 RBAC 能力。

已实现接口：

```text
POST /auth/login
POST /auth/refresh
GET  /admin/auth/users
POST /admin/auth/users
POST /admin/auth/users/{userId}/roles
GET  /admin/auth/roles
POST /admin/auth/roles
POST /admin/auth/roles/{roleId}/permissions
GET  /admin/auth/permissions
POST /admin/auth/permissions
```

已创建表：

```text
auth.auth_users
auth.auth_roles
auth.auth_permissions
auth.auth_user_roles
auth.auth_role_permissions
auth.auth_refresh_tokens
```

Token 中已经包含：

```text
sub
unique_name
user_type
merchant_id
role
permission
security_stamp
```

### 6. Security BuildingBlock

新增共享安全模块：

```text
src/BuildingBlocks/MicroOtcAcquisition.Security
```

已提供：

```text
AddMicroOtcJwtAuthentication
AddMicroOtcAuthorization
ICurrentUser
CurrentUser
PermissionRequirement
PermissionAuthorizationHandler
PermissionPolicyProvider
ClaimNames
JwtOptions
```

它的职责是：

```text
统一 JWT 校验
统一 Claim 名称
统一当前用户读取方式
统一权限策略
让 Gateway 和业务服务具备一致的认证授权行为
```

### 7. Merchant 服务认证接入

Merchant 服务已接入 JWT 与权限验证，并新增验证接口：

```text
GET /admin/merchants/me
```

该接口需要权限：

```text
platform.merchants.manage
```

可用于验证完整链路：

```text
admin-portal -> Gateway -> Merchant -> ICurrentUser -> permission check
```

### 8. admin-portal

平台管理后台已具备：

```text
登录页
后台布局
路由守卫
Pinia auth store
Axios Bearer Token 拦截器
用户管理页面
角色权限管理页面
Dashboard
```

## 未完成

当前仍未完成：

```text
Merchant 真实业务表与 CRUD
Payment 收单订单
Routing 路由规则
Channel 通道适配器
Ledger 记账
Settlement 结算
RabbitMQ 事件发布/消费
Redis 幂等、缓存、限流
Admin BFF
商户后台登录
商户租户隔离
审计日志
EF Core Migration 正式化
OpenIddict / OAuth2 / OIDC 授权服务
服务间 service token / mTLS
```

## 下一阶段计划

建议按以下顺序推进：

1. 完善 Gateway 鉴权策略和权限策略。
2. 完成 Merchant 服务的商户表、商户创建、商户查询、商户状态管理。
3. 让 admin-portal 接入 Merchant 管理页面。
4. 建设 Payment 最小订单模型。
5. 打通 Payment -> Routing -> Channel 的同步调用链路。
6. 在 Payment 成功后发布事件，由 Ledger 消费并记账。
7. 引入 Redis 做订单幂等和请求限流。
8. 新增 Admin BFF，承载后台聚合接口。
9. 建设 merchant-portal 登录与商户租户隔离。

## 阶段总结

当前项目已经完成了微服务体系最关键的地基：

```text
服务拆分
本地编排
基础设施接入
网关转发
认证服务
JWT / Refresh Token
RBAC
公共安全模块
后台管理端基础页面
```

下一步应该从“框架能力”进入“业务闭环”，优先完成 Merchant 和 Payment 两条主线。
