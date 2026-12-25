#nullable enable
using System.ComponentModel;
using System.Reflection;
using System.Text.Json;
using System.Windows;
using ModelContextProtocol.Server;

namespace H.Modules.MCP.Base;

[McpServerToolType]
public abstract class IMcpServerToolBase : IMcpServerTool
{
    protected readonly IUIDispatcher _uiDispatcher;
    protected readonly IMcpServerService _mcpServerService;

    public IMcpServerToolBase(IUIDispatcher uiDispatcher, IMcpServerService mcpServerService)
    {
        _uiDispatcher = uiDispatcher;
        _mcpServerService = mcpServerService;
    }
}
