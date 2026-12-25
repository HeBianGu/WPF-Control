// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

using H.Modules.MCP.Base;
using H.Mvvm.Commands;
using H.Mvvm.ViewModels.Base;
using Microsoft.Extensions.Options;
using System;
using System.Windows.Markup;

namespace H.Modules.MCP.Presenters;

public class MCPViewPresenter : BindableBase, IMCPViewPresenter
{
    private readonly IOptions<MCPServerOptions> _options;
    public MCPViewPresenter(IOptions<MCPServerOptions> options)
    {
        _options = options;
    }
}
