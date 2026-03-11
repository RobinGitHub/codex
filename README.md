# CloudCrm 微服务架构（基于 ABP v10.1.0 开源版）

这次调整为 **ABP 真正可迁移的代码结构**，不再只是通用 ASP.NET 占位：

- 服务启动采用 ABP 标准方式：`builder.AddApplicationAsync<TModule>()` + `app.InitializeApplicationAsync()`
- 各服务引入 `AbpModule`（`DependsOn` + `ConfigureServices`）
- 使用 ABP v10.1.0 包（`Volo.Abp.AspNetCore.Mvc` / `Volo.Abp.Autofac` / `Volo.Abp.Swashbuckle`）
- 网关继续采用 YARP，并增加 Scalar API Reference
- 保留每服务两套测试：`*.Tests`（无授权）+ `*.AuthTests`（授权场景）

## 目录结构

```text
.
├── apps
│   ├── CloudCrm.AuthServer
│   └── CloudCrm.Web
├── aspire
│   ├── CloudCrm.AppHost
│   └── CloudCrm.ServiceDefaults
├── gateways
│   └── CloudCrm.WebGateway
├── services
│   ├── CloudCrm.AdministrationService
│   ├── CloudCrm.IdentityService
│   ├── CloudCrm.OrderingService
│   └── CloudCrm.ProductService (DDD)
├── etc
│   ├── docker
│   ├── helm
│   └── k8s
└── scripts
    └── create-abp-microservice-solution.sh
```

## 官方模板生成（推荐）

仓库已提供脚本：

```bash
./scripts/create-abp-microservice-solution.sh
```

> 说明：当前环境未安装 .NET/ABP CLI，所以未执行该脚本；你在本机执行后可将 ABP 生成的真实模块代码与本仓库结构合并。

## 学习资料导读

- ABP 微服务官方教程学习导读（中文）：`docs/ABP-Microservice-Study-Guide.zh-CN.md`
