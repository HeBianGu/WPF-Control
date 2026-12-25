// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

using H.Controls.Form.PropertyItem.TextPropertyItems.Base;

namespace H.Controls.Form.PropertyItem.TextPropertyItems;

public class CopyTextPropertyItem : CommandsTextPropertyItemBase
{
    public CopyTextPropertyItem(PropertyInfo property, object obj) : base(property, obj)
    {

    }

    [Display(Name = "复制")]
    public DisplayCommand CopyCommand => new DisplayCommand(l =>
    {
        Clipboard.SetText(this.Value?.ToString());
    }, l => !string.IsNullOrEmpty(this.Value));

    protected override IEnumerable<IDisplayCommand> CreateCommands()
    {
        return this.CreateCommands(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.DeclaredOnly);
    }
}