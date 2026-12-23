// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

using System.Windows.Markup;

namespace H.Extensions.FontIcon;

public class GetIconSegoesExtension : MarkupExtension
{
    /// <summary>起始码位（默认覆盖字体全部图标范围）。</summary>
    public int From { get; set; } = 0xE000;
    /// <summary>结束码位（默认覆盖字体全部图标范围）。</summary>
    public int To { get; set; } = 0xF8CC;
    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        var ds = IconSegoeProvider.GetIconSegoes(this.From, this.To);
        return new IconSegoes(ds);
    }
}
