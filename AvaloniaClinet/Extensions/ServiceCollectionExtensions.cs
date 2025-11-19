using AvaloniaClinet.Service;
using AvaloniaClinet.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Extensions
{
    /// <summary>
    /// 依赖注入扩展类
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddViewModel(this IServiceCollection services)
        {
            services.AddSingleton<MainViewModel>();

            services.AddTransient<Page1Model>();

            services.AddTransient<Page1Mode2>();

            services.AddSingleton<INavigationService, NavigationService>();

            services.AddTransient<Page1>();

            services.AddTransient<Page2>();
            return services;
        }
    }
}
