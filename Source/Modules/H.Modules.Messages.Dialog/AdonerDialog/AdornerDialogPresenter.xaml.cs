// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

global using H.Common.Attributes;
global using H.Common.Transitionable;
global using H.Controls.Adorner.Adorner;
global using H.Extensions.Mvvm.ViewModels.Base;
global using H.Services.Message.Dialog;
global using System;
global using System.Linq;
global using System.Threading;
global using System.Threading.Tasks;
global using System.Windows;
global using System.Windows.Documents;
using H.Common.Interfaces;
using H.Globalization.Properties;
using H.Services.Logger;

namespace H.Modules.Messages.Dialog
{
    [Icon("\xEA8F")]
    public partial class AdornerDialogPresenter : DesignPresenterBase, IDialog, ICancelable
    {
        public AdornerDialogPresenter(object presenter)
        {
            this.Presenter = presenter;
            this.HorizontalContentAlignment = HorizontalAlignment.Center;
            this.VerticalContentAlignment = VerticalAlignment.Center;
            this.Padding = new Thickness(10, 6, 10, 6);
            SolidColorBrush background = new SolidColorBrush(Colors.Black) { Opacity = 0.6 };
            background.Freeze();
            this.Background = background;
        }
        private string _title = Resources.Common_Prompt;
        public string Title
        {
            get { return _title; }
            set
            {
                _title = value;
                RaisePropertyChanged();
            }
        }

        public object Presenter { get; set; }

        private ManualResetEvent _waitHandle = new ManualResetEvent(false);
        public async Task<bool?> ShowDialog(UIElement owner = null)
        {
            IocLog.Info(this.Title);
            // 必须在显示与启动等待之前复位，否则快速关闭时 Set 先于 Reset 发生，
            // 导致 Reset 清掉信号使 WaitOne 永久阻塞。
            _waitHandle.Reset();
            UIElement child = PresenterAdorner.GetAdonerElement(owner);
            AdornerLayer layer = AdornerLayer.GetAdornerLayer(child);
            PresenterAdorner adorner = new PresenterAdorner(child, this);
            layer.Add(adorner);
            await this.TransactionShow(adorner);
            return await Task.Run(() =>
            {
                _waitHandle.WaitOne();
                return this.DialogResult;
            });
        }

        #region - IDialogWindow -
        protected virtual async Task TransactionShow(PresenterAdorner presenterAdorner)
        {
            if (this.Transitionable == null && presenterAdorner.Presenter is ITransitionHostable hostable)
                await hostable.Show(presenterAdorner.ContentPresenter);
            else
                await this.Show(presenterAdorner.ContentPresenter);
        }

        protected virtual async Task TransactionClose(PresenterAdorner presenterAdorner)
        {
            if (this.Transitionable == null && presenterAdorner.Presenter is ITransitionHostable hostable)
                await hostable.Close(presenterAdorner.ContentPresenter);
            else
                await this.Close(presenterAdorner.ContentPresenter);
        }
        public bool? DialogResult { get; set; }
        public async void Sumit()
        {
            if (this.CanSumit == null)
            {
                this.DialogResult = true;
                this.Close();
                return;
            }
            var t = this.CanSumit.Invoke();
            if (t == null)
            {
                this.DialogResult = true;
                this.Close();
                return;
            }

            var r = await t;
            if (r != true)
                return;
            this.DialogResult = true;
            this.Close();
        }

        public void Cancel()
        {
            this.DialogResult = false;
            this.Close();
        }

        public void Close()
        {
            try
            {
                Application.Current.Dispatcher.Invoke(async () =>
                {
                    try
                    {
                        UIElement child = PresenterAdorner.GetAdonerElement();
                        AdornerLayer layer = child == null ? null : AdornerLayer.GetAdornerLayer(child);
                        System.Collections.Generic.IEnumerable<PresenterAdorner> adorners = layer?.GetAdorners(child)?.OfType<PresenterAdorner>().Where(x => x.Presenter == this);
                        if (adorners != null)
                        {
                            foreach (PresenterAdorner adorner in adorners)
                            {
                                await this.TransactionClose(adorner);
                                layer.Remove(adorner);
                            }
                        }
                    }
                    finally
                    {
                        // 找不到 adorner 或关闭动画异常时也必须发信号，否则 ShowDialog 的 WaitOne 永久阻塞。
                        _waitHandle.Set();
                    }
                });
            }
            finally
            {
                // 调度本身失败（如正在关闭、Application.Current 为空）时的兜底；ManualResetEvent.Set 可重复调用。
                _waitHandle.Set();
            }
        }

        public Func<Task<bool>> CanSumit { get; set; }
        public bool IsCancel => this.DialogResult == false;
        public DialogButton DialogButton { get; set; } = DialogButton.Sumit;
        public Window Owner { get; set; }
        #endregion

        public ITransitionable Transitionable { get; set; }
        public DataTemplate PresenterTemplate { get; set; }
        public bool UseActionAutoClose { get; set; } = true;
        public bool UseDropShadowEffect { get; set; } = false;
    }
}
