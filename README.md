# Abp.Ddd.Scaffold

> 基于 **ASP.NET Core + ABP Framework** 的企业级 DDD 后端骨架项目，从真实生产项目中提炼最佳实践，开箱即用。

## 📖 项目简介

本项目是一个**干净、可复用的 ABP DDD 分层骨架**，不包含任何业务数据和敏感信息，可直接作为新项目的起点。骨架中的示例模块（数据字典、订单管理）演示了完整的 DDD 分层开发模式。

## 🏗️ 项目结构

```
abp-ddd-scaffold/
├── common.props                          # 全局 MSBuild 属性（版本、语言版本）
├── Scaffold.sln                          # 解决方案文件
├── modules/                              # 业务模块
│   ├── coredomain/                       # 核心领域层（共享基础实体）
│   │   ├── Scaffold.Core.Domain.Shared/  # 共享枚举/常量/本地化
│   │   ├── Scaffold.Core.Domain/         # 实体 + 仓储接口 + Dbo
│   │   ├── Scaffold.Core.Application.Contracts/  # 服务接口 + DTO + 权限
│   │   ├── Scaffold.Core.Application/    # 应用服务实现
│   │   └── Scaffold.Core.EntityFrameworkCore/    # 仓储实现 + EF 映射
│   └── business/                         # 业务功能模块
│       ├── Scaffold.Order.HttpApi/       # Controller（可独立部署的 API 模块）
│       └── Scaffold.Order.Application/   # 业务应用服务
├── services/                             # 启动宿主
│   └── Scaffold.HttpApi.Host/            # Web API 宿主项目
└── README.md
```

## 🎯 核心优点（从生产项目提炼）

### 1. 严格的 DDD 分层架构

| 层 | 项目 | 职责 |
|---|---|---|
| **Domain.Shared** | `Scaffold.Core.Domain.Shared` | 枚举、常量、本地化资源、共享工具类 |
| **Domain** | `Scaffold.Core.Domain` | 实体（聚合根）、仓储接口、Dbo 展示类 |
| **Application.Contracts** | `Scaffold.Core.Application.Contracts` | 服务接口、DTO、权限定义 |
| **Application** | `Scaffold.Core.Application` | 应用服务实现、AutoMapper 配置 |
| **EntityFrameworkCore** | `Scaffold.Core.EntityFrameworkCore` | DbContext、实体映射、仓储实现 |
| **HttpApi** | `Scaffold.Order.HttpApi` | Controller（薄层，只做转发） |
| **Host** | `Scaffold.HttpApi.Host` | 启动宿主、依赖注入配置 |

每层只依赖自己需要的层，**依赖方向严格向下**，不存在循环引用。

### 2. 核心领域层共享设计（CoreDomain 模式）

- **核心实体定义在 `coredomain/` 中**，被所有业务模块共享引用
- 避免了实体在多个模块间的重复定义
- 新业务模块只需引用 `Scaffold.Core.EntityFrameworkCore` 即可使用所有核心实体
- 适合有多租户、多模块共享基础数据的企业场景

### 3. 完善的常量体系

```csharp
// ScaffoldConsts —— 统一管理表名前缀和字段长度
public const string DbTablePrefix = "App";       // 表名前缀
public const int NormalStringLength64 = 64;       // 通用字符串长度
public const int MaxNameLength = 64;              // 业务语义化长度
```

- **表名前缀统一管理**：所有表名以 `App` 开头（如 `AppOrders`），修改前缀只需改一处
- **字段长度常量化**：EF 映射和 DTO 校验共用同一套常量，避免硬编码
- **Schema 统一管理**：MySQL 场景为 null，SQL Server 可配置 Schema

### 4. 精心设计的实体基类选择策略

```csharp
// 根据业务需求灵活选择基类
public class Order : CreationAuditedAggregateRoot<Guid>, IMultiTenant { ... }   // 只记录创建审计
public class DataDictionary : AuditedAggregateRoot<Guid>, ISoftDelete, IMultiTenant { ... }  // 完整审计 + 软删除
```

- **聚合根优先**：核心业务实体继承 `AggregateRoot<Guid>` 及其审计变体
- **多租户支持**：实现 `IMultiTenant` 接口，ABP 自动处理租户隔离
- **软删除**：实现 `ISoftDelete`，数据不会被物理删除
- **构造函数规范**：`protected` 无参构造（EF Core）+ 带参构造（业务创建），`Id = id` 直接赋值

### 5. Create/Update 合并模式

```csharp
public async Task<OrderDto> CreateOrUpdateAsync(CreateOrUpdateOrderDto input)
{
    if (input.Id.HasValue)
        return await UpdateAsync(input.Id.Value, input);  // 更新
    else
        return await CreateAsync(input);                   // 新增
}
```

- **一个 DTO 同时承载创建和更新**，通过 `Id.HasValue` 区分
- 减少 DTO 数量，简化前端调用逻辑
- 新增和更新走不同私有方法，逻辑清晰分离

### 6. 仓储层封装复杂查询

```csharp
// 仓储接口定义业务语义化方法
public interface IOrderRepository : IRepository<Order, Guid>
{
    Task<List<OrderDbo>> GetPagedListAsync(string keyword, OrderStatus? status, ...);
    Task<int> GetCountAsync(string keyword, OrderStatus? status, ...);
}
```

- **AppService 不直接拼 LINQ**，只调用仓储方法
- 仓储层封装多表 Join、动态筛选、分页排序
- **Dbo 展示类**：仓储层返回 Dbo（含冗余字段如 `CreatorUserName`），避免 N+1 查询
- `GetCancellationToken()` 在仓储层强制使用

### 7. 分层权限控制

```csharp
[Authorize(ScaffoldPermissions.Order.Default)]     // 类级别：模块默认权限
public class OrderController : AbpController
{
    [Authorize(ScaffoldPermissions.Order.Create)]   // 方法级别：细粒度权限
    public async Task<OrderDto> CreateOrUpdateAsync(...) { ... }
}
```

- **嵌套静态类**定义权限层级：`GroupName.Module.Action`
- **PermissionDefinitionProvider** 集中注册权限树
- **本地化支持**：权限名称支持中英文切换
- 菜单权限（控制前端菜单显隐）与功能权限（控制后端接口访问）分离

### 8. 多租户开箱即用

```csharp
public class Order : CreationAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }  // ABP 自动注入
}
```

- 实体只需实现 `IMultiTenant`，ABP 自动处理数据隔离
- 租户 Id 在创建时由 ABP 自动填充，无需手动赋值
- DbContext 查询自动添加租户过滤条件

### 9. 业务逻辑封装在实体内

```csharp
// 实体自身封装状态变更逻辑
public void Confirm()
{
    if (Status != OrderStatus.Pending)
        throw new UserFriendlyException("只有待处理状态的订单才能确认");
    Status = OrderStatus.Confirmed;
}
```

- **贫血模型 → 充血模型**：业务规则封装在实体方法中
- AppService 只做编排：获取实体 → 调用实体方法 → 持久化
- 异常在实体层抛出，AppService 层自动传递给前端

### 10. 本地化资源体系

```
Localization/Scaffold/
├── en.json       # 英文
└── zh-Hans.json  # 中文
```

- JSON 资源嵌入为 EmbeddedResource
- `[LocalizationResourceName("Scaffold")]` 标注资源类
- Controller 基类自动设置 `LocalizationResource`
- 业务层使用 `L["Key"]` 读取本地化字符串

### 11. 插件化模块加载

```csharp
// Startup.cs —— 支持动态加载模块 DLL
options.PlugInSources.AddFolder(pluginFolder, SearchOption.AllDirectories);
```

- 启动时自动扫描 `Modules/` 目录下的 DLL
- 新模块只需编译后放入目录，无需修改宿主代码
- 适合微服务场景下的模块热插拔

### 12. 仓储接口 vs 直接使用 IRepository

```csharp
// 方式一：直接使用 ABP 标准仓储（简单场景）
private readonly IRepository<Order, Guid> _repository;

// 方式二：自定义仓储接口（复杂查询场景）
private readonly IOrderRepository _repository;  // 包含自定义查询方法
```

- 简单 CRUD 直接使用 `IRepository<T, Guid>`
- 复杂查询（多表 Join、动态筛选）自定义仓储接口
- 通过 `IDbContextProvider<TDbContext>` 获取 DbContext 实例

## 🚀 快速开始

### 环境要求

- .NET 5.0 SDK
- MySQL 5.7+ / 8.0+
- Redis（可选，用于分布式缓存）

### 运行步骤

```bash
# 1. 克隆项目
git clone https://github.com/yourname/abp-ddd-scaffold.git
cd abp-ddd-scaffold

# 2. 还原依赖
dotnet restore

# 3. 修改数据库连接字符串
# 编辑 services/Scaffold.HttpApi.Host/appsettings.json
# 修改 ConnectionStrings.Default

# 4. 生成数据库迁移（首次运行）
cd services/Scaffold.HttpApi.Host
dotnet ef migrations add Init

# 5. 运行项目
dotnet run --project services/Scaffold.HttpApi.Host
```

访问 `http://localhost:5000/swagger` 查看 Swagger UI。

## 📐 如何新增业务模块

### 步骤 1：在 `modules/coredomain/` 中定义实体

```csharp
// Scaffold.Core.Domain/YourModule/YourEntity.cs
public class YourEntity : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }
    public string Name { get; set; }
    // ...
}
```

### 步骤 2：添加 EF 映射

```csharp
// Scaffold.Core.EntityFrameworkCore/EntityFrameworkCore/ScaffoldDbContextModelCreatingExtensions.cs
builder.Entity<YourEntity>(b =>
{
    b.ToTable(ScaffoldConsts.DbTablePrefix + "YourEntities", ScaffoldConsts.DbSchema);
    b.ConfigureByConvention();
    b.Property(x => x.Name).HasMaxLength(ScaffoldConsts.NormalStringLength64);
});
```

### 步骤 3：定义 DTO 和服务接口

```csharp
// Scaffold.Core.Application.Contracts/YourModule/IYourEntityAppService.cs
public interface IYourEntityAppService : IApplicationService { ... }
```

### 步骤 4：实现应用服务

```csharp
// Scaffold.Core.Application/YourModule/YourEntityAppService.cs
public class YourEntityAppService : ApplicationService, IYourEntityAppService { ... }
```

### 步骤 5：创建 Controller

```csharp
// modules/business/Scaffold.YourModule.HttpApi/YourEntityController.cs
[Route("api/scaffold/your-entity")]
public class YourEntityController : AbpController { ... }
```

## 🛠️ 技术栈

| 组件 | 版本 | 说明 |
|---|---|---|
| .NET | 5.0 | 运行时 |
| ABP Framework | 4.4.0 | DDD 框架（开源版） |
| Entity Framework Core | 5.0 | ORM |
| MySQL | 5.7+ / 8.0+ | 数据库（Pomelo 驱动） |
| Serilog | 4.1.0 | 结构化日志 |
| NPOI | 2.7.0 | Excel 导出 |
| Swashbuckle | 6.1.5 | Swagger UI |

## 📁 命名规范

| 前缀 | 用途 | 示例 |
|---|---|---|
| `Scaffold.Core.*` | 核心领域层 | `Scaffold.Core.Domain` |
| `Scaffold.Order.*` | 业务模块 | `Scaffold.Order.HttpApi` |
| `Scaffold.HttpApi.Host` | 启动宿主 | — |

## 📄 License

MIT License

## 🙏 致谢

- [ABP Framework](https://abp.io/) - 企业级 DDD 框架
- [Volo.Abp.*](https://www.nuget.org/packages?q=Volo.Abp) - ABP 官方 NuGet 包
