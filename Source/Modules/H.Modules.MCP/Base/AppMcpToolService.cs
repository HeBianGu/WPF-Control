#nullable enable
using System.Text.Json;
using ModelContextProtocol.Server;

namespace H.Modules.MCP.Base;

/// <summary>
/// 面向 AI 意图的 MCP 工具薄封装。
/// 所有对 WPF 对象的读写都通过 IUiDispatcher 切回 UI 线程，避免跨线程访问异常。
/// 后续可在此类继续追加 VisionMaster 业务工具（如读取流程节点、触发检测等）。
/// </summary>
[McpServerToolType]
public class AppMcpToolService : McpServerToolServiceBase
{
    public AppMcpToolService(IUIDispatcher uiDispatcher, IMcpServerService mcpServerService) : base(uiDispatcher, mcpServerService)
    {

    }
    [McpServerTool]
    [Description("读取 WPF 应用当前状态，包括程序名称、版本、主窗口标题与 MCP 服务信息。")]
    public Task<string> GetAppState(CancellationToken cancellationToken) =>
            _uiDispatcher.InvokeAsync(() =>
            {
                var assembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
                var version = assembly.GetName().Version?.ToString() ?? "unknown";
                return JsonSerializer.Serialize(new
                {
                    ApplicationName = assembly.GetName().Name,
                    Version = version,
                    MainWindowTitle = Application.Current?.MainWindow?.Title,
                    McpRunning = _mcpServerService.IsRunning,
                    TransportMode = MCPServerOptions.Instance.TransportMode,
                    Endpoint = MCPServerOptions.Instance.GetEndpoint()
                });
            }, cancellationToken);

    [McpServerTool]
    [Description("读取 WPF 主窗口的标题。")]
    public Task<string> GetMainWindowTitle(CancellationToken cancellationToken) =>
        _uiDispatcher.InvokeAsync(
            () => Application.Current?.MainWindow?.Title ?? string.Empty,
            cancellationToken);

    [McpServerTool]
    [Description("将 WPF 主窗口的标题更新为指定内容。")]
    public Task<string> SetMainWindowTitle(string title, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("窗口标题不能为空。", nameof(title));

        return _uiDispatcher.InvokeAsync(() =>
        {
            if (Application.Current?.MainWindow is { } window)
                window.Title = title;
            return $"窗口标题已更新：{title}";
        }, cancellationToken);
    }
}
