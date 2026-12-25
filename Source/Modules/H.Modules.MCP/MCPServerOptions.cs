// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

using H.Controls.Form.Attributes;
using H.Controls.Form.PropertyItem.TextPropertyItems;
using H.Controls.Form.PropertyItems;
using H.Extensions.Common;
using H.Extensions.Setting;
using H.Services.Setting;
using Microsoft.Extensions.Options;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace H.Modules.MCP;

public enum TransportMode
{
    http = 0,
    stdio
}

/// <summary>
/// MCP 服务配置。由框架 IocSetting 在启动时从应用设置目录加载
/// （默认 &lt;设置目录&gt;/MCPServerOptions.json），可在系统设置界面中修改并保存。
/// </summary>
[Display(Name = "MCP服务设置", GroupName = SettingGroupNames.GroupSystem, Description = "配置内嵌 MCP 服务的启停与传输方式")]
public sealed class MCPServerOptions : IocOptionInstance<MCPServerOptions>, IMCPServerOptions
{
    public MCPServerOptions()
    {
        _Http.PropertyChanged += OnNestedChanged;
        _Stdio.PropertyChanged += OnNestedChanged;
    }

    private void OnNestedChanged(object sender, PropertyChangedEventArgs e)
    {
        RaisePropertyChanged(nameof(MCPJson));
    }

    private string _ServerName;
    [ReadOnly(true)]
    [Display(Name = "服务名称", Description = "启用内嵌 MCP 服务的服务名称")]
    public string ServerName
    {
        get { return _ServerName; }
        set
        {
            _ServerName = value;
            RaisePropertyChanged();
        }
    }

    public override void LoadDefault()
    {
        base.LoadDefault();
        this.ServerName = ApplicationProvider.Product;
    }

    private bool _Enabled = true;
    /// <summary>
    /// 是否在应用启动时自动开启 MCP 服务。设为 false 可完全关闭，不占用任何端口。
    /// </summary>
    [DefaultValue(true)]
    [Display(Name = "启用MCP服务", Description = "关闭后主程序不会启动 MCP 服务，也不占用本地端口")]
    public bool Enabled
    {
        get { return _Enabled; }
        set
        {
            _Enabled = value;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(MCPJson));
        }
    }

    /// <summary>
    /// 传输方式：http（Streamable HTTP，默认）或 stdio（由 MCP Host 拉起主程序）。
    /// </summary>
    private TransportMode _TransportMode = TransportMode.http;
    [DefaultValue(TransportMode.http)]
    [Display(Name = "传输方式", Description = "http：手动启动主程序后按 URL 连接；stdio：由 MCP Host 拉起")]
    public TransportMode TransportMode
    {
        get { return _TransportMode; }
        set
        {
            _TransportMode = value;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(MCPJson));
        }
    }

    public bool UseHttp() => this.TransportMode == TransportMode.http;
    public bool Usestdio() => this.TransportMode == TransportMode.stdio;

    private McpHttpOptions _Http = new McpHttpOptions();
    /// <summary>HTTP 传输配置。</summary>
    [BindingVisiblableMethodName(nameof(UseHttp))]
    [PropertyItem(typeof(FormPropertyItem))]
    [Display(Name = "HTTP配置")]
    public McpHttpOptions Http
    {
        get { return _Http; }
        set
        {
            if (_Http != null)
                _Http.PropertyChanged -= OnNestedChanged;
            _Http = value;
            if (_Http != null)
                _Http.PropertyChanged += OnNestedChanged;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(MCPJson));
        }
    }

    private McpStdioOptions _Stdio = new McpStdioOptions();
    /// <summary>stdio 传输配置。</summary>
    [BindingVisiblableMethodName(nameof(Usestdio))]
    [PropertyItem(typeof(FormPropertyItem))]
    [Display(Name = "stdio配置")]
    public McpStdioOptions Stdio
    {
        get { return _Stdio; }
        set
        {
            if (_Stdio != null)
                _Stdio.PropertyChanged -= OnNestedChanged;
            _Stdio = value;
            if (_Stdio != null)
                _Stdio.PropertyChanged += OnNestedChanged;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(MCPJson));
        }
    }

    /// <summary>
    /// 按当前配置动态生成的 MCP 客户端连接器配置（WorkBuddy / Claude Desktop / Cursor 等），
    /// 使用 <see cref="McpConnectorConfig"/> 模型 + System.Text.Json 序列化，可直接复制。
    /// </summary>
    [JsonIgnore]
    [PropertyItem(typeof(CopyTextPropertyItem))]
    [Display(Name = "连接器Mcp.json", Description = "根据当前传输方式与地址动态生成，复制到 WorkBuddy 的 MCP 服务管理")]
    public string MCPJson
    {
        get
        {
            return McpConnectorConfig.CreateJson(this, this.ServerName ?? ApplicationProvider.Product);
        }
    }

    public string GetEndpoint()
    {
        return this.UseHttp()
                        ? $"{this.Http.Urls.TrimEnd('/')}{this.Http.Endpoint}"
                        : "stdio";
    }
}

public sealed class McpHttpOptions : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;

    private string _Urls = "http://127.0.0.1:3001";
    /// <summary>只监听本机回环地址，避免对外网暴露无鉴权的本地控制接口。</summary>
    [Display(Name = "监听地址", Description = "仅建议使用 127.0.0.1 回环地址")]
    public string Urls
    {
        get { return _Urls; }
        set
        {
            _Urls = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Urls)));
        }
    }

    private string _Endpoint = "/mcp";
    /// <summary>MCP Streamable HTTP 端点路径，客户端 URL 需与此一致。</summary>
    [Display(Name = "端点路径", Description = "客户端连接地址为 监听地址 + 端点路径")]
    public string Endpoint
    {
        get { return _Endpoint; }
        set
        {
            _Endpoint = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Endpoint)));
        }
    }
}

public sealed class McpStdioOptions : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;

    private string _Argument = "--mcp";
    /// <summary>stdio 模式下由 MCP Host 传入的启动参数，默认 --mcp。</summary>
    [Display(Name = "启动参数", Description = "MCP Host 拉起主程序时传入的参数，用于切换到 stdio 模式")]
    public string Argument
    {
        get { return _Argument; }
        set
        {
            _Argument = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Argument)));
        }
    }
}
