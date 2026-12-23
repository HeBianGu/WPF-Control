// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace H.Extensions.FontIcon;

/// <summary>
/// 描述一个由宿主或业务模块通过依赖注入提供的图标字体来源。
/// 只需提供字体资源的绝对 pack URI（含 #字体家族名），例如：
/// pack://application:,,,/H.Controls.ShapeBox;component/Assets/GeometryIcons.ttf#GeometryIcons
/// </summary>
public interface IIconFontSource
{
    Uri Uri { get; }
}

public sealed class IconFontSource : IIconFontSource
{
    public IconFontSource(Uri uri)
    {
        Uri = uri ?? throw new ArgumentNullException(nameof(uri));
    }

    public IconFontSource(string uri) : this(new Uri(uri, UriKind.Absolute))
    {
    }

    public Uri Uri { get; }
}

/// <summary>
/// 将各层注册的 <see cref="IIconFontSource"/> 组装成 WPF FontFamily 回退链。
/// 首项按注册顺序决定；WPF 的 FontFamily(string) 无法直接解析逗号分隔的绝对 pack URI，
/// 因此以 pack://application:,,,/ 为基 URI 调用 FontFamily(Uri, string)。
/// </summary>
public static class IconFontFallbackFactory
{
    /// <summary>通用 UI 兜底字体 URI。始终排在回退链末尾，避免其旧版保留码位覆盖自有图标字体。</summary>
    public const string SegoeFluentIconsUri =
        "pack://application:,,,/H.Extensions.FontIcon;component/Assets/Segoe Fluent Icons.ttf#Segoe Fluent Icons";

    public static FontFamily Create(IEnumerable<IIconFontSource> sources)
    {
        var uris = sources?.Select(x => x?.Uri)
            .Where(x => x != null)
            .Distinct()
            .OrderBy(x => string.Equals(x.OriginalString, SegoeFluentIconsUri, StringComparison.OrdinalIgnoreCase) ? 1 : 0)
            .Select(x => x.OriginalString)
            .ToArray();
        if (uris == null || uris.Length == 0)
            return null;

        return new FontFamily(new Uri("pack://application:,,,/"), string.Join(", ", uris));
    }

    /// <summary>组装回退链并写入应用程序资源字典，供 DynamicResource SystemKeys.FontFamilyIcon 使用。</summary>
    public static FontFamily Apply(IEnumerable<IIconFontSource> sources, object resourceKey)
    {
        var family = Create(sources);
        if (family != null && Application.Current != null)
            Application.Current.Resources[resourceKey] = family;
        return family;
    }
}
