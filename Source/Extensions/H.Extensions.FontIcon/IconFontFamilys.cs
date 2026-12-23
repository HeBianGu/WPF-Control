// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

using System;
using System.Windows.Media;

namespace H.Extensions.FontIcon;

/// <summary>
/// 字体族静态入口，供设计期预览与个别需要固定字体的场景使用。
/// 运行时全局图标字体由依赖注入的 <see cref="IIconFontSource"/> 经
/// <c>UseThemeIconFont()</c> 组装并写入 SystemKeys.FontFamilyIcon。
/// </summary>
public static class IconFontFamilys
{
    public static FontFamily SystemSegoeMDL2Asset => new FontFamily("Segoe MDL2 Assets");

    public static FontFamily SystemSegoeFluentIcons => new FontFamily("Segoe Fluent Icons");

    public static FontFamily ResourceSegoeMDL2Asset =>
        new FontFamily(new Uri("pack://application:,,,/H.Extensions.FontIcon;component/Assets/Segoe MDL2 Assets.ttf", UriKind.Absolute),
            "./#Segoe MDL2 Assets");

    public static FontFamily ResourceSegoeFluentIcons =>
        new FontFamily(new Uri("pack://application:,,,/H.Extensions.FontIcon;component/Assets/Segoe Fluent Icons.ttf", UriKind.Absolute),
            "./#Segoe Fluent Icons");
}
