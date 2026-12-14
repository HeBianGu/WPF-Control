// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

using H.Globalization.Properties;
using H.Services.Logger;
using System.Reflection;

namespace H.Modules.Messages.Dialog
{
    public static class AdornerDialog
    {
        public static async Task<bool?> ShowPresenter(object presenter, Action<IDialog> action = null, Func<Task<bool>> canSumit = null)
        {
            AdornerDialogPresenter dialog = new AdornerDialogPresenter(presenter);
            dialog.MinWidth = 100;
            dialog.CanSumit = canSumit;
            action?.Invoke(dialog);
            dialog.Title = dialog.Title ?? presenter.GetType().GetCustomAttribute<DisplayAttribute>()?.Name ?? Resources.Common_Prompt;
            return await dialog.ShowDialog();
        }

        public static async Task<T> ShowAction<P, T>(P presenter, Func<IDialog, P, T> func = null, Action<IDialog> action = null)
        {
            AdornerDialogPresenter dialog = new AdornerDialogPresenter(presenter);
            dialog.MinWidth = 100;
            dialog.MinHeight = 100;
            dialog.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
            dialog.VerticalAlignment = System.Windows.VerticalAlignment.Center; dialog.HorizontalContentAlignment = System.Windows.HorizontalAlignment.Center;
            dialog.VerticalContentAlignment = System.Windows.VerticalAlignment.Center;
            action?.Invoke(dialog);
            dialog.Title = dialog.Title ?? presenter.GetType().GetCustomAttribute<DisplayAttribute>()?.Name ?? Resources.Common_Prompt;
            T result = default;
#pragma warning disable CS4014 // 由于此调用不会等待，因此在调用完成前将继续执行当前方法
            Task.Run(() =>
            {
                try
                {
                    result = func.Invoke(dialog, presenter);
                }
                finally
                {
                    // 确保后台动作无论成功或异常都关闭弹窗并发出等待信号，避免 ShowDialog 永久阻塞。
                    if (dialog.UseActionAutoClose)
                    {
                        dialog.DialogResult = true;
                        dialog.Close();
                    }
                }
            });
#pragma warning restore CS4014 // 由于此调用不会等待，因此在调用完成前将继续执行当前方法
            await dialog.ShowDialog();
            return result;
        }

    }
}
