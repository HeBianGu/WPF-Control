// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

namespace H.Extensions.Behvaiors.ContextMenus;

public class ContextMenuOpeningEventArgsBehavior : Behavior<FrameworkElement>
{
    protected override void OnAttached()
    {
        base.OnAttached();
        this.AssociatedObject.ContextMenuOpening += this.AssociatedObject_ContextMenuOpening; ;
    }

    protected override void OnDetaching()
    {
        base.OnDetaching();
        this.AssociatedObject.ContextMenuOpening -= this.AssociatedObject_ContextMenuOpening; ;

    }


    public static ContextMenuEventArgs GetContextMenuEventArgs(DependencyObject obj)
    {
        return (ContextMenuEventArgs)obj.GetValue(ContextMenuEventArgsProperty);
    }

    public static void SetContextMenuEventArgs(DependencyObject obj, ContextMenuEventArgs value)
    {
        obj.SetValue(ContextMenuEventArgsProperty, value);
    }

    public static readonly DependencyProperty ContextMenuEventArgsProperty =
        DependencyProperty.RegisterAttached("ContextMenuEventArgs", typeof(ContextMenuEventArgs), typeof(ContextMenuOpeningEventArgsBehavior), new PropertyMetadata(default(ContextMenuEventArgs), OnContextMenuEventArgsChanged));

    static public void OnContextMenuEventArgsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        DependencyObject control = d as DependencyObject;

        ContextMenuEventArgs n = (ContextMenuEventArgs)e.NewValue;

        ContextMenuEventArgs o = (ContextMenuEventArgs)e.OldValue;
    }


    private void AssociatedObject_ContextMenuOpening(object sender, ContextMenuEventArgs e)
    {
        ContextMenuOpeningEventArgsBehavior.SetContextMenuEventArgs(this.AssociatedObject.ContextMenu, e);
    }
}
