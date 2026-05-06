# Micro OTC Acquisition 学习记录

本文用于记录本项目从零搭建微服务系统的过程、阶段成果和涉及的微服务知识点。

## 2026-04-29 阶段总结：基础骨架、Docker 基础设施、Auth 用户表

### 当前已完成内容

项目已经从零搭建出一套基于 .NET Aspire + Vue 的微服务学习骨架。

后端技术：

```text
.NET 10
ASP.NET Core Web API
.NET Aspire
PostgreSQL
Redis
RabbitMQ
Docker Desktop + WSL2
ASP.NET Core Identity password hashing
```

前端技术：

```text
Vue 3
TypeScript
Vite
```

当前服务拆分：

```text
Gateway       网关服务
Auth          身份认证服务
Merchant      商户服务
Customer      商户用户服务
Channel       渠道服务
Onboarding    进件服务
Account       账户服务
Ledger        账本/钱包服务
Payment       收单订单服务
Pricing       费率服务
Routing       路由服务
Settlement    结算服务
Callback      回调服务
Notification  通知服务
```

当前前端：

```text
admin-portal      总后台
merchant-portal   商户后台
```

基础设施已经通过 Docker 跑起来：

```text
PostgreSQL
Redis
RabbitMQ
```

并且由 Aspire AppHost 管理。

## 关键文件

Aspire 编排入口：

```text
MicroOtcAcquisition.AppHost/AppHost.cs
```

通用服务配置：

```text
MicroOtcAcquisition.ServiceDefaults/Extensions.cs
```

Auth 用户表实体：

```text
src/Services/Auth/MicroOtcAcquisition.Auth.Api/Domain/AuthUser.cs
```

Auth 数据库上下文：

```text
src/Services/Auth/MicroOtcAcquisition.Auth.Api/Data/AuthDbContext.cs
```

Admin 种子数据：

```text
src/Services/Auth/MicroOtcAcquisition.Auth.Api/Data/AuthDbSeeder.cs
```

Auth 服务启动配置：

```text
src/Services/Auth/MicroOtcAcquisition.Auth.Api/Program.cs
```

总后台页面：

```text
frontend/admin-portal/src/App.vue
```

商户后台页面：

```text
frontend/merchant-portal/src/App.vue
```

## 身份认证当前进度

目前已经创建身份认证表：

```text
auth.auth_users
```

字段：

```text
Id
UserType
MerchantId
UserName
NormalizedUserName
DisplayName
Email
NormalizedEmail
PhoneNumber
PasswordHash
PasswordHashAlgorithm
SecurityStamp
Status
AccessFailedCount
LockoutEndUtc
LastLoginAtUtc
CreatedAtUtc
UpdatedAtUtc
```

默认 admin：

```text
用户名：admin
密码：Admin@123456
邮箱：admin@micro-otc.local
用户类型：Platform
状态：Active
```

密码不是明文，使用：

```text
ASP.NET Core Identity PasswordHasherV3
```

后续认证路线：

```text
当前阶段：ASP.NET Core Identity password hashing
下一阶段：OpenIddict
目标能力：OAuth2 / OpenID Connect / JWT / Refresh Token
```

## 启动项目

先确认 Docker Desktop 已启动，然后执行：

```powershell
cd D:\MicroOTCAcquisition
dotnet run --project .\MicroOtcAcquisition.AppHost\MicroOtcAcquisition.AppHost.csproj
```

Aspire 会管理：

```text
14 个后端服务
2 个 Vue 前端
PostgreSQL
Redis
RabbitMQ
Aspire Dashboard
```

## 微服务知识点提取

### 1. 服务拆分

当前项目已经从单体应用拆成多个服务：

```text
Auth
Merchant
Payment
Ledger
Settlement
...
```

核心知识点：

```text
服务边界
领域职责
独立部署
独立扩容
服务间依赖
```

学习重点：

```text
什么应该拆成服务
什么应该只是模块
服务之间如何通信
服务之间如何避免强耦合
```

### 2. AppHost / 服务编排

`MicroOtcAcquisition.AppHost` 是本地微服务编排入口。

它负责启动：

```text
后端服务
前端服务
数据库
Redis
RabbitMQ
```

对应知识点：

```text
本地服务编排
开发环境资源管理
服务依赖关系
基础设施生命周期
```

类似企业里的：

```text
Docker Compose
Kubernetes
Helm
```

Aspire 是 .NET 生态里更适合本地开发的编排方式。

### 3. ServiceDefaults

`MicroOtcAcquisition.ServiceDefaults` 是所有服务共享的默认配置。

它统一处理：

```text
健康检查
服务发现
OpenTelemetry
HTTP 客户端韧性
默认监控端点
```

对应微服务知识点：

```text
横切关注点
统一观测
统一健康检查
统一服务调用规范
```

这类能力不属于业务，但每个服务都需要。

### 4. 健康检查

每个服务目前都有：

```text
/health
/alive
```

用途：

```text
判断服务是否可用
判断服务是否存活
供 Aspire / Docker / Kubernetes 检查
```

对应知识点：

```text
Readiness Probe
Liveness Probe
服务自愈
容器健康检查
```

### 5. Docker 基础设施

当前用 Docker 跑：

```text
PostgreSQL
Redis
RabbitMQ
```

对应知识点：

```text
容器
镜像
容器生命周期
端口映射
数据卷
本地基础设施隔离
```

当前阶段采用：

```text
业务服务：本机 dotnet 进程
前端：本机 npm dev server
基础设施：Docker 容器
```

这是开发阶段常见模式。

### 6. PostgreSQL

目前 Auth 服务已经接 PostgreSQL，并创建：

```text
auth.auth_users
```

对应知识点：

```text
服务独立数据库
Schema 隔离
连接字符串注入
ORM 映射
数据库初始化
```

后续要学习：

```text
EF Core Migration
数据库版本管理
每个服务是否独立库
跨服务数据如何避免 join
```

### 7. Redis

Redis 已经作为基础设施接入，但业务还没用。

后续适合用于：

```text
登录验证码
token 黑名单
幂等 key
分布式锁
限流计数器
热点配置缓存
路由规则缓存
```

对应知识点：

```text
缓存
过期时间
分布式锁
幂等控制
限流
```

### 8. RabbitMQ

RabbitMQ 已经作为基础设施接入，但业务还没用。

后续适合用于：

```text
订单成功事件
渠道回调事件
账务记账事件
商户通知事件
结算生成事件
```

对应知识点：

```text
异步消息
事件驱动
最终一致性
消息重试
死信队列
消费幂等
```

这是 OTC 收单系统的重要知识点。

### 9. OpenTelemetry

`ServiceDefaults` 里已经接了 OpenTelemetry。

用途：

```text
链路追踪
指标采集
日志关联
服务调用观测
```

对应知识点：

```text
TraceId
SpanId
分布式链路追踪
Metrics
Observability
```

后续当请求变成：

```text
Gateway -> Payment -> Routing -> Channel -> Ledger
```

就可以在 Aspire Dashboard 里看完整链路。

### 10. 身份认证

当前选型：

```text
ASP.NET Core Identity password hashing
后续 OpenIddict
```

对应知识点：

```text
用户表
密码哈希
登录认证
JWT
Refresh Token
OAuth2
OpenID Connect
RBAC
多租户身份隔离
```

系统会有两类用户：

```text
平台用户 Platform
商户用户 Merchant
```

当前 `auth_users` 已通过：

```text
UserType
MerchantId
```

预留了这个边界。

### 11. 多租户

虽然还没完整实现，但表结构已经开始体现多租户：

```text
MerchantId
UserType
```

后续商户后台的数据都要按：

```text
当前登录用户所属 MerchantId
```

做隔离。

对应知识点：

```text
Tenant
数据隔离
权限边界
商户上下文
租户级配置
```

### 12. 配置化

当前已经有雏形：

```text
appsettings.Development.json
Aspire IncludeInfrastructure
Auth SeedAdmin
```

后续业务配置会扩展到：

```text
商户费率
渠道路由
结算周期
渠道参数
回调地址
IP 白名单
```

对应知识点：

```text
配置中心
动态配置
配置版本
配置生效时间
灰度配置
```

## 当前阶段还没做的事

还没有完成：

```text
登录接口
JWT token
Refresh token
角色权限表
菜单权限
商户表
商户用户表
订单表
账本表
EF Core migration 正式迁移
RabbitMQ 事件发布消费
Redis 幂等/缓存
Gateway 真实反向代理
```

当前阶段完成的是：

```text
基础设施
服务骨架
身份用户表
admin 种子
```

## 建议下一阶段顺序

建议按以下顺序推进：

```text
1. Auth 服务：登录接口
2. Auth 服务：JWT / Refresh Token
3. Auth 服务：角色、权限、菜单
4. Gateway：统一鉴权
5. Merchant 服务：商户表和创建商户接口
6. Admin Portal：登录页 + 总后台布局接真实接口
7. Merchant Portal：商户后台登录和租户隔离
8. RabbitMQ：订单/账务事件基础封装
```

下一步最优先：

```text
admin 登录接口 + JWT
```

因为有了登录，两个后台和后续服务鉴权才有主线。

## 2026-04-29 阶段追加：Auth 登录、后台用户、角色权限接口

本阶段在 Auth 服务中补充了第一版认证和 RBAC 能力。

已新增表：

```text
auth.auth_roles
auth.auth_permissions
auth.auth_user_roles
auth.auth_role_permissions
auth.auth_refresh_tokens
```

已新增接口：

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

已验证：

```text
admin 登录成功
Access Token 正常生成
Refresh Token 写入数据库，数据库只保存哈希
Bearer Token 可访问后台用户、角色、权限接口
新增后台用户接口可用
```

详细接口和表结构见：

```text
docs/auth-api-and-tables.md
```

## 远程服务器部署理解

当前 Aspire 拉取的是本机 Docker Desktop。

本地开发模式：

```text
本机
├── Aspire AppHost
├── .NET 微服务进程
├── Vue dev server
└── Docker Desktop
    ├── PostgreSQL
    ├── Redis
    └── RabbitMQ
```

远程服务器更推荐：

```text
Docker Compose
或 Kubernetes
```

学习路线：

```text
阶段 1：本地 Aspire 跑所有服务
阶段 2：给每个服务写 Dockerfile
阶段 3：生成 docker-compose.yml，在远程服务器跑
阶段 4：学习 Kubernetes
阶段 5：生产环境拆数据库/Redis/MQ 到独立托管服务
```
