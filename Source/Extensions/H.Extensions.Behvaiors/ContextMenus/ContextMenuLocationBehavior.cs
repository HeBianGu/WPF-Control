// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

namespace H.Extensions.Behvaiors.ContextMenus;

[Obsolete("改用var localtion = cm.TranslatePoint(new Point(), diagram);计算相对位置")]
public class ContextMenuLocationBehavior : Behavior<FrameworkElement>
{

    public static Point GetLocation(DependencyObject obj)
    {
        return (Point)obj.GetValue(LocationProperty);
    }

    public static void SetLocation(DependencyObject obj, Point value)
    {
        obj.SetValue(LocationProperty, value);
    }

    public static readonly DependencyProperty LocationProperty =
        DependencyProperty.RegisterAttached("Location", typeof(Point), typeof(ContextMenuLocationBehavior), new PropertyMetadata(default(Point), OnLocationChanged));

    static public void OnLocationChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        DependencyObject control = d as DependencyObject;

        Point n = (Point)e.NewValue;

        Point o = (Point)e.OldValue;
    }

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

    private void AssociatedObject_ContextMenuOpening(object sender, ContextMenuEventArgs e)
    {
        ContextMenuLocationBehavior.SetLocation(this.AssociatedObject.ContextMenu, new Point(e.CursorLeft, e.CursorTop));
    }
}
