// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

namespace H.Styles.Controls;

public class ExpanderKeys
{
    public static ComponentResourceKey Default => new ComponentResourceKey(typeof(ExpanderKeys), "S.Expander.Default");

    public static ComponentResourceKey ToggleRight => new ComponentResourceKey(typeof(ExpanderKeys), "S.Expander.Toggle.Right");
}

internal static class ExpanderIcons
{
    public const string ChevronDown = "\ue70d"; // 向下折线箭头。
    public const string ChevronUp = "\ue70e"; // 向上折线箭头。
}