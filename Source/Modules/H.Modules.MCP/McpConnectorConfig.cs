// Copyright (c) HeBianGu Authors. All Rights Reserved.
// Author: HeBianGu
// Github: https://github.com/HeBianGu/WPF-Control
// Document: https://hebiangu.github.io/WPF-Control-Docs
// Licensed under the MIT License (the "License")

using System.Text.Json;
using System.Text.Json.Serialization;

namespace H.Modules.MCP;

/// <summary>
/// MCP 客户端连接器配置模型，对应 WorkBuddy / Claude Desktop / Cursor 等使用的 mcp.json 结构。
/// 由 <see cref="MCPServerOptions.MCPJson"/> 按当前设置动态构建并序列化，供用户一键复制。
/// </summary>
public sealed class McpConnectorConfig
{
    public const string DefaultServerName = "visionmaster";

    private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
    {
        WriteIndented = true
    };

    [JsonPropertyName("mcpServers")]
    public Dictionary<string, McpConnectorServer> McpServers { get; set; } = new Dictionary<string, McpConnectorServer>();

    /// <summary>
    /// 按当前 MCP 服务配置构建连接器配置，并序列化为可复制的 JSON 文本。
    /// </summary>
    public static string CreateJson(IMCPServerOptions options, string serverName = DefaultServerName)
    {
        McpConnectorServer server;

        if (options.TransportMode == TransportMode.stdio)
        {
            string argument = options.Stdio?.Argument;
            server = McpConnectorServer.CreateStdio(GetCurrentExecutablePath(),
                string.IsNullOrWhiteSpace(argument) ? null : new[] { argument });
        }
        else
        {
            server = McpConnectorServer.CreateHttp(options.GetEndpoint());
        }

        var config = new McpConnectorConfig();
        config.McpServers[serverName] = server;
        return JsonSerializer.Serialize(config, SerializerOptions);
    }

    /// <summary>获取当前主程序 exe 的绝对路径，统一使用正斜杠，便于粘贴到客户端配置。</summary>
    private static string GetCurrentExecutablePath()
    {
        string path = Environment.ProcessPath;
        if (string.IsNullOrWhiteSpace(path))
            path = Assembly.GetEntryAssembly()?.Location;

        return path?.Replace('\\', '/') ?? string.Empty;
    }
}

/// <summary>
/// 单个 MCP 连接器条目。HTTP 模式输出 type + url；stdio 模式输出 command + args。
/// </summary>
public sealed class McpConnectorServer
{
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string Type { get; set; }

    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string Url { get; set; }

    [JsonPropertyName("command")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string Command { get; set; }

    [JsonPropertyName("args")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string[] Args { get; set; }

    public static McpConnectorServer CreateHttp(string url)
    {
        return new McpConnectorServer { Type = "http", Url = url };
    }

    public static McpConnectorServer CreateStdio(string command, string[] args)
    {
        return new McpConnectorServer { Command = command, Args = args };
    }
}
