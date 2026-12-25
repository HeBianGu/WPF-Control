// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

using H.Modules.MCP;
using H.Modules.MCP.Base;
using H.Modules.MCP.Presenters;
using H.Services.Setting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Windows.Threading;

namespace System;

public static class Extension
{
    /// <summary>
    /// 将内嵌 MCP 服务注册到 ApplicationBase 的 IServiceCollection。
    /// 配置由框架 IocSetting 托管，主窗口 Loaded 后自动启动服务。
    /// </summary>
    public static IServiceCollection AddMCP(this IServiceCollection services, Action<IMCPServerOptions> setupAction = null)
    {
        services.AddOptions();
        var dispatcher = Application.Current?.Dispatcher ?? Dispatcher.CurrentDispatcher;
        services.TryAddSingleton<IUIDispatcher>(new WpfUiDispatcher(dispatcher));
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IMcpServerToolService, AppMcpToolService>());
        services.TryAddSingleton<IMcpServerService, McpServerService>();
        services.TryAddSingleton<IMCPViewPresenter, MCPViewPresenter>();
        if (setupAction != null)
            services.Configure<MCPServerOptions>(o => setupAction(o));
        return services;
    }

    /// <summary>
    /// 注册外部业务 MCP 工具。工具类继承 IMcpServerToolBase（实现 IMcpServerTool），
    /// 在工具方法上标注 [McpServerTool] 与 [Description] 即可被 MCP 客户端发现。
    /// </summary>
    public static IServiceCollection AddMcpServerTool<TTool>(this IServiceCollection services)
        where TTool : class, IMcpServerToolService
    {
        // 业务工具继承 ApplicationMcpTool 时，用子类替换默认工具，避免基础工具重复暴露
        if (typeof(AppMcpToolService).IsAssignableFrom(typeof(TTool)) && typeof(TTool) != typeof(AppMcpToolService))
        {
            for (int i = services.Count - 1; i >= 0; i--)
            {
                ServiceDescriptor descriptor = services[i];
                if (descriptor.ServiceType == typeof(IMcpServerToolService) &&
                    descriptor.ImplementationType == typeof(AppMcpToolService))
                {
                    services.RemoveAt(i);
                }
            }
        }

        services.TryAddEnumerable(ServiceDescriptor.Singleton<IMcpServerToolService, TTool>());
        return services;
    }

    /// <summary>
    /// 将 MCP 配置接入框架设置结构：把 MCPServerOptions.Instance 加入 IocSetting，
    /// 随启动流程加载/保存，并显示在系统设置界面中。
    /// 在 AppUIBase.Configure 中调用 app.UseMCP() 即可。
    /// </summary>
    public static IApplicationBuilder UseMCP(this IApplicationBuilder app, Action<IMCPServerOptions> setupAction = null)
    {
        setupAction?.Invoke(MCPServerOptions.Instance);
        IocSetting.Instance.Add(MCPServerOptions.Instance);
        return app;
    }
}
