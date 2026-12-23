// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

using Microsoft.Extensions.DependencyInjection;

namespace H.Extensions.FontIcon;
public static class Extension
{
    /// <summary>注册 Segoe Fluent Icons 通用 UI 兜底图标字体，始终位于回退链末尾。</summary>
    public static IServiceCollection AddSegoeFluentIconFont(this IServiceCollection services)
    {
        return services.AddSingleton<IIconFontSource>(
            new IconFontSource(IconFontFallbackFactory.SegoeFluentIconsUri));
    }
}
