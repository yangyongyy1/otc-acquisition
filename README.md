# OTC Acquisition

基于 **.NET Aspire + ASP.NET Core + Vue 3** 的 OTC 收单微服务学习项目。

这个仓库用于从零搭建一套接近企业级形态的收单系统骨架，重点覆盖微服务拆分、网关、认证授权、服务发现、可观测性、基础设施编排、后台管理端和后续交易链路。

## 技术栈

后端：

- .NET 10
- .NET Aspire AppHost
- ASP.NET Core Minimal API
- YARP Reverse Proxy
- JWT Bearer
- ASP.NET Core Identity PasswordHasher
- EF Core + PostgreSQL
- Redis
- RabbitMQ
- OpenTelemetry

前端：

- Vue 3
- TypeScript
- Vite
- Pinia
- Vue Router
- Element Plus
- Axios

## 项目结构

```text
MicroOtcAcquisition.AppHost/          Aspire 本地编排入口
MicroOtcAcquisition.ServiceDefaults/  服务发现、健康检查、OpenTelemetry、HttpClient 韧性配置
src/BuildingBlocks/                   共享基础模块
src/Services/                         后端微服务
frontend/admin-portal/                平台管理后台
frontend/merchant-portal/             商户后台
docs/                                 项目文档与阶段进度
scripts/                              本地辅助脚本
```

## 当前微服务

```text
Gateway       外部 API 网关
Auth          身份认证、用户、角色、权限
Merchant      商户生命周期与配置
Customer      商户用户/客户
Channel       通道能力与适配
Onboarding    通道进件编排
Account       账户主体
Ledger        钱包与账本
Payment       收单订单生命周期
Pricing       费率与手续费
Routing       多通道路由
Settlement    结算
Callback      上游回调
Notification  商户通知
```

目前大部分业务服务已经具备基础运行骨架，核心业务闭环仍在建设中。

## 已完成能力

- Aspire 统一编排后端服务、前端应用、PostgreSQL、Redis、RabbitMQ。
- 所有服务接入 `ServiceDefaults`，具备健康检查、服务发现、OpenTelemetry、HttpClient resilience。
- Gateway 接入 YARP，已配置 Auth 与 Merchant 的基础路由。
- Auth 服务已完成第一版登录、JWT、Refresh Token、用户管理、角色管理、权限管理。
- 新增公共 `MicroOtcAcquisition.Security` BuildingBlock，统一 JWT 校验、当前用户上下文、权限策略。
- Gateway 已接入统一 JWT 鉴权，公开 `/auth/**`，保护 `/admin/**`。
- Merchant 服务已接入认证授权，并提供权限验证示例接口。
- admin-portal 已具备登录页、后台布局、路由守卫、token 拦截器、用户管理、角色权限管理页面。

详细进度见：

```text
docs/development-progress.md
docs/auth-api-and-tables.md
```

## 本地启动

先确认 Docker Desktop 已启动，然后执行：

```powershell
dotnet run --project .\MicroOtcAcquisition.AppHost\MicroOtcAcquisition.AppHost.csproj
```

Aspire 会启动：

```text
后端微服务
admin-portal
merchant-portal
PostgreSQL
Redis
RabbitMQ
Aspire Dashboard
```

## 构建验证

后端：

```powershell
dotnet build .\MicroOtcAcquisition.sln
```

平台管理后台：

```powershell
cd .\frontend\admin-portal
npm install
npm run build
```

商户后台：

```powershell
cd .\frontend\merchant-portal
npm install
npm run build
```

## 默认账号

开发环境默认平台管理员：

```text
用户名：admin
密码：Admin@123456
角色：SUPER_ADMIN
```

默认权限：

```text
platform.users.manage
platform.roles.manage
platform.permissions.manage
platform.merchants.manage
```

## 当前推荐开发顺序

1. 完善 Gateway 统一鉴权与权限策略。
2. 完成 Merchant 服务的商户管理最小闭环。
3. 建设 Payment -> Routing -> Channel -> Ledger 的收单主链路。
4. 接入 RabbitMQ 事件发布/消费。
5. 接入 Redis 幂等、缓存、限流。
6. 建设 Admin BFF，承载后台聚合接口。
7. 完善商户后台登录、租户隔离与商户侧权限。

## 安全说明

当前 JWT 签名密钥仅用于本地开发。生产环境必须通过环境变量、密钥管理服务或部署平台 Secret 注入，不能使用仓库中的开发配置。
