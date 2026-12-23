// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

using H.Extensions.FontIcon;
using H.Modules.Theme;
using H.Services.Common.Theme;
using H.Services.Setting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace System
{
    public static class Extension
    {

        public static IServiceCollection AddTheme(this IServiceCollection services, Action<IThemeOptions> setupAction = null)
        {
            services.AddOptions();
            services.TryAdd(ServiceDescriptor.Singleton<ILoadThemeOptionsService, LoadThemeOptionsService>());
            services.TryAdd(ServiceDescriptor.Singleton<ISwitchThemeViewPresenter, SwitchThemeViewPresenter>());
            services.TryAdd(ServiceDescriptor.Singleton<IColorThemeViewPresenter, ColorThemeViewPresenter>());
            if (setupAction != null)
                services.Configure(new Action<ThemeOptions>(setupAction));
            return services;
        }
        [Obsolete("AddTheme")]
        public static IServiceCollection AddLoadThemeOptionsService(this IServiceCollection services, Action<IThemeOptions> setupAction = null)
        {
            services.AddOptions();
            services.TryAdd(ServiceDescriptor.Singleton<ILoadThemeOptionsService, LoadThemeOptionsService>());
            if (setupAction != null)
                services.Configure(new Action<ThemeOptions>(setupAction));
            return services;
        }

        public static IServiceCollection AddColorThemeViewPresenter(this IServiceCollection services, Action<IColorThemeOptions> setupAction = null)
        {
            services.AddOptions();
            services.TryAdd(ServiceDescriptor.Singleton<IColorThemeViewPresenter, ColorThemeViewPresenter>());
            if (setupAction != null)
                services.Configure(new Action<ThemeOptions>(setupAction));
            return services;
        }

        public static IServiceCollection AddThemeSegoeFluentIconFont(this IServiceCollection services, Action<IColorThemeOptions> setupAction = null)
        {
            return services.AddSegoeFluentIconFont();
        }


        public static IApplicationBuilder UseThemeOptions(this IApplicationBuilder builder, Action<IThemeOptions> option = null)
        {
            IocSetting.Instance.Add(ThemeOptions.Instance);
            option?.Invoke(ThemeOptions.Instance);
            return builder;
        }

        /// <summary>
        /// 从依赖注入容器获取各层注册的 IIconFontSource，组装 FontFamily 回退链并写入 SystemKeys.FontFamilyIcon。
        /// 替代主题设置中的 IconFontFamily 手动选择。
        /// </summary>
        public static void UseThemeIconFont(this IApplicationBuilder app)
        {
            var sources = H.Iocable.Ioc.Services.GetServices<IIconFontSource>();
            IconFontFallbackFactory.Apply(sources, H.Themes.SystemKeys.FontFamilyIcon);
        }

        /// <summary>UseThemeIconFont 的别名，兼容既有调用。</summary>
        public static void UseIconFontFallback(this IApplicationBuilder app)
        {
            app.UseThemeIconFont();
        }

        //public static IServiceCollection AddSwitchThemeViewPresenter(this IServiceCollection services, Action<ISwitchThemeOptions> setupAction = null)
        //{
        //    services.AddOptions();
        //    services.TryAdd(ServiceDescriptor.Singleton<ISwitchThemeViewPresenter, SwitchThemeViewPresenter>());
        //    if (setupAction != null)
        //        services.Configure(new Action<SwitchThemeOptions>(setupAction));
        //    return services;
        //}

        //public static IApplicationBuilder UseSwithThemeOptions(this IApplicationBuilder builder, Action<ISwitchThemeOptions> option = null)
        //{
        //    IocSetting.Instance.Add(SwitchThemeOptions.Instance);
        //    option?.Invoke(SwitchThemeOptions.Instance);
        //    return builder;
        //}
    }
}
