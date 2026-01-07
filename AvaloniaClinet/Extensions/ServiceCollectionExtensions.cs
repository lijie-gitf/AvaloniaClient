using AvaloniaClinet.Service;
using AvaloniaClinet.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaClinet.Extensions
{
    /// <summary>
    /// 依赖注入扩展类
    /// </summary>
    public static class ServiceCollectionExtensions
    {

        /// <summary>
        /// 注入视图模型
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddViewModel(this IServiceCollection services)
        {

            services.AddTransient<Page1>();

            services.AddTransient<Page2>();

            //services.AddSingleton<MainWindow>();//用户会话视图用单例

            services.AddSingleton<UserChatControlView>();//用户会话视图用单例


            services.AddTransient<ChatControlView>();//聊天视图模型瞬时，共享一个页面，虚拟号列表在大数据量快速切换下会崩溃

            services.AddTransient<SettingsWindow>();//设置页面用瞬时
            services.AddTransient<AccountStorageView>();
            return services;
        }
        /// <summary>
        /// 注入页面视图
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddView(this IServiceCollection services)
        {
            services.AddSingleton<MainViewModel>();//主窗口模型用单例

            services.AddTransient<Page1Model>();

            services.AddTransient<Page1Mode2>();

            services.AddSingleton<UserChatControlViewModel>();//用户会话模型用单例

            services.AddSingleton<ChatViewModel>();//聊天视图模型用单例
            services.AddSingleton<MainWindowModel>();//主窗口视图模型
            services.AddTransient<LoginViewModel>();//登录视图模型
            services.AddTransient<SettingsWindowModel>();//设置页面视图模型
            services.AddTransient<AccountStorageViewModel>();
            //services.AddSingleton<LoginWindowModel>();

            return services;
        }

        /// <summary>
        /// 注入服务
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddService(this IServiceCollection services)
        {
            services.AddSingleton<INavigationService, NavigationService>();//单例，在桌面程序中，不干预的话，只会在应用程序关闭释放，用瞬时有内存溢出风险
            return services;


        }
    }
}
