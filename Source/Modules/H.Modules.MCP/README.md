# H.Modules.MCP 内嵌 MCP 服务

本模块把 MCP Server 作为独立服务放进框架 `WPF-Control` 的 `Modules` 目录，供 `H.App.VisionMaster.UI` 及所有派生 App（全量版 / Halcon / OpenCV）共享。MCP Server 与 WPF UI 同进程运行，共享主程序 IoC 中的服务；工具调用统一经 `IUIDispatcher` 切回 UI 线程，可安全访问主窗口、ViewModel 和主程序服务。

## 文件结构

| 文件 | 职责 |
|---|---|
| `Extension.cs` | `AddMCP()` / `AddMcpServerTool<TTool>()` / `UseMCP()` 注册与配置接入扩展 |
| `IMCPServerOptions.cs`、`MCPServerOptions.cs` | 配置契约与配置对象，继承框架 `IocOptionInstance<T>`，由 `IocSetting` 托管 |
| `McpConnectorConfig.cs` | 客户端连接器配置模型（`mcpServers` 结构），由 `MCPJson` 动态构建并用 `System.Text.Json` 序列化 |
| `Base/IMcpServerService.cs` | 服务契约，继承 `IMainWindowLoadedService` 与 `IAppExitService` |
| `Base/McpServerService.cs` | 服务实现：主窗口 Loaded 后启动 HTTP（Kestrel）或 stdio 传输，汇总所有 `IMcpServerTool` |
| `Base/IMcpServerTool.cs`、`Base/IMcpServerToolBase.cs` | 外部工具标记接口与基类（提供 `_uiDispatcher`、`_mcpServerService`） |
| `Base/ApplicationMcpTool.cs` | 框架默认工具集（`get_app_state`、`get_main_window_title`、`set_main_window_title`） |
| `Base/IUIDispatcher.cs` | WPF Dispatcher 调度抽象，保证工具回到 UI 线程 |
| `Base/IMCPViewPresenter.cs`、`Presenters/*`、`Themes/Generic.xaml` | 模块呈现器与资源字典，供设置/扩展界面复用 |

## 启动与生命周期

应用侧只需两处调用（均在 `H.App.VisionMaster.UI/AppUIBase.cs`）：

```csharp
// ConfigureServices：注册服务、UI 调度器、默认工具
services.AddMCP();

// Configure：将配置接入框架设置结构
app.UseMCP();
```

完整链路：

1. `ApplicationBase` 构造时执行 `ConfigureServices`，`AddMCP()` 注册 `IOptions<MCPServerOptions>`、`IUIDispatcher`、`IMcpServerService`、`ApplicationMcpTool` 及外部追加的工具。
2. `ApplicationBase.OnStartup` 执行 `Configure()`，`UseMCP()` 把 `MCPServerOptions.Instance` 加入 `IocSetting.Instance`，使其出现在系统设置界面。
3. `OnSplashScreen` 阶段 `IocSetting.Instance.Load()` 从设置目录加载 `MCPServerOptions.json`（首次运行用默认值）。
4. 主窗口 `Loaded` 时 `ApplicationBase` 遍历 `IMainWindowLoadedService` 并调用 `Loaded(s, e)`；`McpServerService.Loaded` 触发 `StartAsync()`，按配置启动 HTTP 或 stdio 传输。此时主窗口已显示，设置已就绪。
5. 主程序退出时 `ApplicationBase.OnExit` 遍历 `IAppExitService`，调用 `McpServerService.Dispose()` 停止 Kestrel / stdio Host。

启动失败（例如端口被占用）只记录日志，不会阻断主程序启动。

## 配置说明（框架设置结构）

配置由框架的 `IocOptionInstance<MCPServerOptions>` 托管，默认保存在应用设置目录的 `MCPServerOptions.json`（路径由 `AppPaths.Instance.Setting` 决定，而不是 `configs/mcp.json`）。可在系统设置 → **系统 → MCP服务设置** 中直接修改并保存。

| 字段 | 默认值 | 说明 |
|---|---|---|
| `Enabled` | `true` | 设为 `false` 可完全关闭 MCP，不监听端口 |
| `TransportMode` | `http` | `http`：Streamable HTTP，手动启动主程序后按 URL 连接；`stdio`：由 MCP Host 以 `--mcp` 拉起 |
| `Http.Urls` | `http://127.0.0.1:3001` | 只监听本机回环地址，避免对外暴露无鉴权的本地控制接口 |
| `Http.Endpoint` | `/mcp` | Streamable HTTP 端点路径，客户端 URL 为 `Urls + Endpoint` |
| `Stdio.Argument` | `--mcp` | stdio 模式下由 Host 传入的启动参数 |

传输方式与监听地址完全由 `MCPServerOptions` 决定，不解析命令行参数；如需切换 stdio 模式，先在设置中把 `TransportMode` 改为 `stdio` 并保存。也可在 `AddMCP` 中通过代码覆盖默认值：`services.AddMCP(x => { x.Enabled = true; x.Http.Urls = "http://127.0.0.1:3005"; });`

### 连接器配置自动生成（MCPJson）

设置界面中的 **连接器Mcp.json** 不是固定字符串，而是由 `McpConnectorConfig.CreateJson(options)` 按当前配置动态构建的：

- `McpConnectorConfig` / `McpConnectorServer` 定义客户端 `mcp.json` 的强类型结构（`mcpServers` → `type`/`url` 或 `command`/`args`）；
- 通过 `System.Text.Json.JsonSerializer` 序列化（`WriteIndented = true`），`[JsonIgnore(Condition = WhenWritingNull)]` 保证 HTTP 与 stdio 两种模式只输出各自需要的字段；
- `Enabled`、`TransportMode`、`Http.Urls`、`Http.Endpoint`、`Stdio.Argument` 变化时会自动触发 `MCPJson` 属性通知，复制按钮取到的始终是当前值；
- 该派生字段标注了 `[JsonIgnore]`，不会写入 `MCPServerOptions.json` 设置文件；
- HTTP 模式生成：

```json
{
  "mcpServers": {
    "visionmaster": {
      "type": "http",
      "url": "http://127.0.0.1:3001/mcp"
    }
  }
}
```

- stdio 模式使用当前进程 exe 绝对路径与 `Stdio.Argument` 生成：

```json
{
  "mcpServers": {
    "visionmaster": {
      "command": "D:/path/to/H.App.VisionMaster.exe",
      "args": ["--mcp"]
    }
  }
}
```

## 注册外部业务工具

框架定义了 `IMcpServerTool` 接口、`IMcpServerToolBase` 抽象基类与 `ApplicationMcpTool` 默认工具类。推荐外部项目直接继承 `ApplicationMcpTool`（保留 `get_app_state` 等基础工具并追加业务方法），并通过 `AddMcpServerTool<TTool>()` 注册：注册时会自动用子类替换默认 `ApplicationMcpTool`，避免工具重复暴露。

```csharp
// 1. 定义业务工具：继承 ApplicationMcpTool
[McpServerToolType]
public class VisionMasterMcpTool : ApplicationMcpTool
{
    public VisionMasterMcpTool(IUIDispatcher uiDispatcher, IMcpServerService mcpServerService)
        : base(uiDispatcher, mcpServerService) { }

    [McpServerTool]
    [Description("读取当前 VisionMaster 项目名称。")]
    public Task<string> GetProjectName(CancellationToken cancellationToken = default) =>
        _uiDispatcher.InvokeAsync(() => IocProject.Instance?.Current?.Title ?? string.Empty, cancellationToken);
}

// 2. 在 AppUIBase.ConfigureServices 中注册
services.AddMCP();
services.AddMcpServerTool<VisionMasterMcpTool>();
```

也可直接实现 `IMcpServerToolBase` 并注册为 `IMcpServerTool` 的独立工具（此时与默认工具并存）。启动 MCP 服务时，`McpServerService` 从主容器收集所有 `IMcpServerTool` 实例，以**已构造好的实例**注入 MCP 子容器并调用 `WithTools(...)`，外部工具可直接访问主程序的全部服务。

**必须遵守**：

- 访问 WPF 控件、窗口、ViewModel 或任何非线程安全的主程序状态，一律包在 `_uiDispatcher.InvokeAsync(...)` 中。
- `[Description]` 写清楚用途和参数含义，SDK 会按方法名自动生成 snake_case 工具名（如 `GetProjectName` → `get_project_name`）。
- 耗时操作不要阻塞 UI 线程；stdio 模式下所有日志只能写到 stderr，禁止往 stdout 写内容。

## 接入 WorkBuddy

**HTTP 模式（推荐，手动启动主程序）**

1. 启动任一 VisionMaster App，确认设置中 `Enabled: true`、`TransportMode: http`。
2. WorkBuddy → MCP 服务管理 → 添加 MCP：
   ```json
   {
     "mcpServers": {
       "visionmaster": {
         "type": "http",
         "url": "http://127.0.0.1:3001/mcp"
       }
     }
   }
   ```
3. 启用/信任后新开对话即可调用工具。主程序关闭则服务停止，重开后无需重新配置。

**stdio 模式（由 WorkBuddy 拉起主程序）**

先在设置中把 `TransportMode` 设为 `stdio` 并保存，再配置：

```json
{
  "mcpServers": {
    "visionmaster": {
      "command": "D:/path/to/H.App.VisionMaster.exe",
      "args": []
    }
  }
}
```

## 安全提示

- 默认只绑定 `127.0.0.1`，不开放外部网络访问；如需局域网访问，应先增加鉴权（Token / OAuth）再修改 `Http.Urls`。
- 暴露给 AI 的工具应具备明确边界，避免直接提供任意脚本执行或文件删除能力；所有写操作建议先做参数校验。
