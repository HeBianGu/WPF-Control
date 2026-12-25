#nullable enable
using H;
using H.Common.Interfaces;
using H.Services.Common.SplashScreen;

namespace H.Modules.MCP.Base;

/// <summary>
/// 内嵌 MCP 服务生命周期接口。
/// 继承 IMainWindowLoadedService：主窗口加载完成后由 ApplicationBase 调用 Loaded 启动服务；
/// 继承 IAppExitService：主程序退出时由 ApplicationBase.OnExit 自动释放。
/// </summary>
public interface IMcpServerService : IAppExitService, IMainWindowLoadedService
{
    bool IsRunning { get; }

    Task StartAsync();

    Task StopAsync();
}
