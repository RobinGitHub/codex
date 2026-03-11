# CloudCrm 架构说明（ABP v10.1.0 OSS）

## 本次修正重点

- 所有核心服务均改为 **ABP 模块启动模型**：
  - `AbpModule` + `[DependsOn(...)]`
  - `builder.AddApplicationAsync<TModule>()`
  - `app.InitializeApplicationAsync()`
- API 层统一提供公开与受保护端点（`public` / `secure`）
- 继续保留 YARP 网关并支持 Swagger + Scalar

## 技术栈

- ABP Framework 10.1.0（开源版）
- ASP.NET Core 8
- YARP
- OpenTelemetry
- Docker / Kubernetes / Helm

## 与官方模板对齐建议

1. 在本机安装 ABP CLI 与 .NET SDK。
2. 执行 `./scripts/create-abp-microservice-solution.sh` 生成官方微服务基线。
3. 将官方生成模块与你当前 `services/*` 业务目录合并。
4. 按服务拆分数据库、迁移、缓存、事件总线与 CI/CD。
