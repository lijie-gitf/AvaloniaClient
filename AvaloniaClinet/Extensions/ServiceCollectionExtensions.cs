using AvaloniaClinet.Const;
using AvaloniaClinet.Model;
using AvaloniaClinet.Service;
using AvaloniaClinet.ViewModels;
using IM.Application.IServices;
using IM.Application.Services;
using IM.Sqlsugar.Db;
using Microsoft.Extensions.DependencyInjection;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.IO;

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
            services.AddSingleton<LoginViewModel>();//登录视图模型，这里用单例是为了方便测试，后续改瞬时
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
            services.AddTransient<IUserAccountService, UserAccountService>();
            return services;


        }

        /// <summary>
        /// 注入数据库
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddDbService(this IServiceCollection services)
        {
            //注入仓储
            services.AddScoped(typeof(Repository<>));
            services.AddScoped<ISqlSugarClient>(s =>
            {

                var connectionString = $" {Path.Combine(Directory.GetCurrentDirectory(), UserInfo.CurrentUser.UserId.ToString(), "IM.db")}";
                SqlSugarClient sqlSugar = new SqlSugarClient(new List<ConnectionConfig>
                {
                  new ConnectionConfig{
                    DbType = SqlSugar.DbType.Sqlite,
                    ConfigId="Message",//消息相关db
                    ConnectionString=string.Format(ConnectionString.MessageConnectionString, UserInfo.CurrentUser.UserId.ToString()),
                    IsAutoCloseConnection=true ,
                    ConfigureExternalServices=new ConfigureExternalServices() {
                    EntityService=(x,p)=>
                    { //处理列名
                        p.DbColumnName = UtilMethods.ToUnderLine(p.DbColumnName);//驼峰转下划线方法
                    },
                        EntityNameService = (x, p) => //处理表名
                        {
                            p.DbTableName = UtilMethods.ToUnderLine(p.DbTableName);//驼峰转下划线方法
                        }

                    }
                  },
                  new ConnectionConfig{

                   DbType = SqlSugar.DbType.Sqlite,
                    ConfigId="Session",//会话相关db
                    ConnectionString=string.Format(ConnectionString.SessionConnectionString, UserInfo.CurrentUser.UserId.ToString()),
                    IsAutoCloseConnection=true ,
                    ConfigureExternalServices=new ConfigureExternalServices() {
                    EntityService=(x,p)=>
                    { //处理列名
                        p.DbColumnName = UtilMethods.ToUnderLine(p.DbColumnName);//驼峰转下划线方法
                    },
                        EntityNameService = (x, p) => //处理表名
                        {
                            p.DbTableName = UtilMethods.ToUnderLine(p.DbTableName);//驼峰转下划线方法
                        }

                    }
                  }
                },
                 db =>
                 {
                     //每次上下文都会执行

                     //获取IOC对象不要求在一个上下文
                     //var log=s.GetService<Log>()

                     //获取IOC对象要求在一个上下文
                     //var appServive = s.GetService<IHttpContextAccessor>();
                     //var log= appServive?.HttpContext?.RequestServices.GetService<Log>();

                     db.GetConnection("Message").Aop.OnLogExecuting = (sql, pars) =>
                     {
                         Console.WriteLine("111");
                     };
                     db.GetConnection("Session").Aop.OnLogExecuting = (sql, pars) =>
                     {
                         Console.WriteLine("111");
                     };
                 }
                );

                return sqlSugar;
            });

            return services;
        }
    }
}
