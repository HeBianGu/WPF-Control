// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

namespace H.Extensions.FontIcon;

/// <summary>
/// 图标码位提供器。默认基于 <see cref="FontIcons.CodePoints"/>，只产出字体中实际存在的图标，避免空白码位。
/// </summary>
public static class IconSegoeProvider
{
    /// <summary>枚举 Segoe Fluent Icons 1.56 字体中的全部图标码位（U+E001–U+F8CC，共 2033 个）。</summary>
    public static IEnumerable<IconSegoe> GetIconSegoes()
    {
        return GetIconSegoes(FontIcons.CodePoints);
    }

    /// <summary>枚举指定码位集合中的图标。</summary>
    public static IEnumerable<IconSegoe> GetIconSegoes(IEnumerable<int> codePoints)
    {
        foreach (int codePoint in codePoints)
        {
            yield return Create(codePoint);
        }
    }

    /// <summary>枚举指定闭区间内、字体实际包含的图标。</summary>
    public static IEnumerable<IconSegoe> GetIconSegoes(int from, int to)
    {
        return GetIconSegoes(FontIcons.CodePoints.Where(x => x >= from && x <= to));
    }

    private static IconSegoe Create(int codePoint)
    {
        string unicodeChar = char.ConvertFromUtf32(codePoint);
        return new IconSegoe() { CodePoint = codePoint, Key = codePoint.ToKey(), Value = unicodeChar, CodeKey = codePoint.ToCodeKey() };
    }

    private static string ToKey(this int v)
    {
        return $"&#x{v:X};";
    }

    public static string ToCodeKey(this int v)
    {
        return $"\\x{v:X}";
    }
    public static string ToIconSegoe(this int v)
    {
        return v.ToString().ToIconSegoe();
    }
    public static string ToIconSegoe(this string v)
    {
        string unicodeString = "E" + v;
        int unicodeValue = Convert.ToInt32(unicodeString, 16);
        string unicodeChar = char.ConvertFromUtf32(unicodeValue);
        return unicodeChar;
    }
}
