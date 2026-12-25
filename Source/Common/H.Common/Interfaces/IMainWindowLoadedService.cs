// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

namespace H.Common.Interfaces;

/// <summary>
///  主窗口加载完成后会加载的接口
/// </summary>
public interface IMainWindowLoadedService
{
    void Loaded(object sender, RoutedEventArgs e);
}