#nullable enable
using H;
using H.Iocable;
using H.Services.Logger;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Server;
using System.Diagnostics;
using System.Reflection;

namespace H.Modules.MCP.Base;

/// <summary>
/// 内嵌 MCP 服务实现：与 WPF UI 同进程运行，共享主程序 IoC 中的服务实例。
/// 主窗口 Loaded 后按 IocSetting 加载的配置启动 HTTP（Kestrel）或 stdio 传输；
/// 所有通过 IMcpServerTool 注册的工具都会汇总暴露给 MCP 客户端。
/// </summary>
public sealed class McpServerService : IMcpServerService
{
    private readonly IUIDispatcher _uiDispatcher;
    private readonly IOptions<MCPServerOptions> _options;
    private WebApplication? _httpApp;
    private IHost? _stdioHost;
    private readonly object _sync = new();

    public McpServerService(IUIDispatcher uiDispatcher, IOptions<MCPServerOptions> options)
    {
        _uiDispatcher = uiDispatcher;
        _options = options;
    }

    public IMCPServerOptions Options => _options.Value;

    public bool IsRunning => _httpApp is not null || _stdioHost is not null;

    /// <summary>
    /// ApplicationBase.OnStartup 在主窗口 Loaded 时统一回调 IMainWindowLoadedService。
    /// 此时设置已加载、主窗口已显示，启动 MCP 服务不会影响主程序启动流程。
    /// </summary>
    public void Loaded(object sender, RoutedEventArgs e)
    {
        _ = StartAsync();
    }

    public async Task StartAsync()
    {
        //_options.Value.ApplyCommandLine(args);
        if (!Options.Enabled)
            return;

        lock (_sync)
        {
            if (IsRunning)
                return;
        }

        try
        {
            // 在 StartAsync 阶段再从主容器解析工具，避免工具构造依赖 IMcpServerService 时形成循环依赖
            IMcpServerToolService[] tools = Ioc.GetAssignableFromServices<IMcpServerToolService>().Distinct().ToArray();

            if (Options.TransportMode == TransportMode.stdio)
                await StartStdioAsync(tools);
            else
                await StartHttpAsync(tools);

            string endpoint = Options.GetEndpoint();
            Trace.TraceInformation($"[MCP] 服务已启动：transport={Options.TransportMode}, endpoint={endpoint}, tools={tools.Length}");
        }
        catch (Exception ex)
        {
            // 端口占用或配置错误不应导致主程序无法启动，仅记录日志
            Trace.TraceError($"[MCP] 服务启动失败：{ex}");
            try
            {
                IocLog.Error(ex);
            }
            catch
            {
                // 日志服务不可用时忽略
            }
        }
    }

    public async Task StopAsync()
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource();
        cts.CancelAfter(TimeSpan.FromSeconds(2));

        if (_httpApp is not null)
        {
            await _httpApp.StopAsync(cts.Token);
            await _httpApp.DisposeAsync();
            _httpApp = null;
        }

        if (_stdioHost is not null)
        {
            await _stdioHost.StopAsync(cts.Token);
            _stdioHost.Dispose();
            _stdioHost = null;
        }
    }

    public void Dispose()
    {
        try
        {
            StopAsync().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Trace.TraceError($"[MCP] 服务停止异常：{ex}");
        }
    }

    private void RegisterSharedServices(IServiceCollection services, IMcpServerToolService[] tools)
    {
        services.AddSingleton(_uiDispatcher);
        services.AddSingleton<IMcpServerService>(this);
        services.AddSingleton(_options);
        // 以主容器中已构造好的实例注册到 MCP 子容器，使外部工具可直接使用主程序的全部服务
        foreach (IMcpServerToolService tool in tools)
            services.AddSingleton(tool.GetType(), tool);
    }

    /// <summary>
    /// 用主容器中已构造好的工具实例创建 McpServerTool 定义。
    /// 注意：必须显式转换为 IEnumerable&lt;McpServerTool&gt; 调用非泛型 WithTools 重载，
    /// 否则直接传数组会被重载解析为 WithTools&lt;TToolType&gt;(builder, TToolType target)，
    /// 导致把数组当成单个工具实例扫描，最终注册的工具数为 0。
    /// </summary>
    private static IEnumerable<McpServerTool> CreateTools(IMcpServerToolService[] tools)
    {
        foreach (IMcpServerToolService tool in tools.Distinct())
        {
            foreach (MethodInfo method in tool.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (method.IsDefined(typeof(McpServerToolAttribute), true))
                    yield return McpServerTool.Create(method, tool);
            }
        }
    }

    private async Task StartHttpAsync(IMcpServerToolService[] tools)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls(Options.Http.Urls);
        builder.Logging.ClearProviders();
        builder.Logging.AddDebug();

        RegisterSharedServices(builder.Services, tools);
        builder.Services
            .AddMcpServer()
            .WithHttpTransport()
            .WithTools((IEnumerable<McpServerTool>)CreateTools(tools));

        var app = builder.Build();
        app.MapMcp(Options.Http.Endpoint);
        await app.StartAsync();
        _httpApp = app;
    }

    private async Task StartStdioAsync(IMcpServerToolService[] tools)
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Logging.ClearProviders();
        // stdio 模式下日志必须写入 stderr，避免污染 stdout 的 MCP 协议流
        builder.Logging.AddConsole(options =>
            options.LogToStandardErrorThreshold = LogLevel.Trace);

        RegisterSharedServices(builder.Services, tools);
        builder.Services
            .AddMcpServer()
            .WithStdioServerTransport()
            .WithTools((IEnumerable<McpServerTool>)CreateTools(tools));

        var host = builder.Build();
        await host.StartAsync();
        _stdioHost = host;
    }
}
