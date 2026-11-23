// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

using H.Common.Commands;
using System.IO;

namespace H.Extensions.Process
{
    public class ShowFileSelectStartProcess : MarkupCommandBase
    {
        public override void Execute(object parameter)
        {
            if (parameter is string filePath)
                filePath.StartProcessSelectFile();
        }

        public override bool CanExecute(object parameter)
        {
            if (parameter is string filePath)
                return File.Exists(filePath);
            return base.CanExecute(parameter);
        }
    }
}
