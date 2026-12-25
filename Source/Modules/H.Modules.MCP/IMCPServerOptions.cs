// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

namespace H.Modules.MCP;

/// <summary>
/// MCP 服务配置的对外契约，供 AddMCP(Action&lt;IMCPServerOptions&gt;) 与 MCP 工具读取。
/// 实际配置对象由框架的 IocOptionInstance&lt;MCPServerOptions&gt; 托管，
/// 随 IocSetting 一起加载、保存并显示在设置界面中。
/// </summary>
public interface IMCPServerOptions
{
    /// <summary>启用内嵌 MCP 服务的服务名称。</summary>
    string ServerName { get; set; }
    /// <summary>是否启用内嵌 MCP 服务。</summary>
    bool Enabled { get; set; }

    /// <summary>传输方式：http（Streamable HTTP，默认）或 stdio（由 MCP Host 拉起）。</summary>
    TransportMode TransportMode { get; set; }

    /// <summary>HTTP 传输配置。</summary>
    McpHttpOptions Http { get; set; }

    /// <summary>stdio 传输配置。</summary>
    McpStdioOptions Stdio { get; set; }

    string GetEndpoint();
}
