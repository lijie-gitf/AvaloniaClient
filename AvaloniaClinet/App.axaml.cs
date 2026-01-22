using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using AvaloniaClinet.Const;
using AvaloniaClinet.Extensions;
using AvaloniaClinet.Manager;
using AvaloniaClinet.Model;
using AvaloniaClinet.Service;
using AvaloniaClinet.ViewModels;
using AvaloniaClinet.Views;
using Example;
using IM.Application;
using IM.Application.IManager;
using IM.Application.IServices;
using IM.Application.Services;
using IM.Core;
using IM.Sqlsugar.Db;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using Prism.DryIoc;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Navigation.Regions;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.IO;

namespace AvaloniaClinet;

public partial class App : PrismApplication
{
    public new static PrismApplication Current => (PrismApplication)Application.Current;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
       
        base.Initialize();
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        var vm = Container.Resolve<MainWindowModel>();
        var logVm = Container.Resolve<LoginViewModel>();
        vm.CurrentPage = logVm;
        var mainWindow= Container.Resolve<MainWindow>();
        mainWindow.DataContext = vm;
    }

    protected override void InitializeShell(AvaloniaObject shell)
    {
        base.InitializeShell(shell);
        MapViewModelSetting();
        // 显示主窗口（Avalonia 特有）
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {


            var vm = Container.Resolve<MainWindowModel>();
            desktop.MainWindow = (Window)shell;
            desktop.MainWindow.DataContext = vm;
        }
    }
    //public override void OnFrameworkInitializationCompleted()
    //{
    //    MapViewModelSetting();
    //    if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
    //    {
    //        desktop.MainWindow = Container.Resolve<MainWindow>();
    //        var vm = Container.Resolve<MainWindowModel>();
    //        var logVm = Container.Resolve<LoginViewModel>();
    //        vm.CurrentPage = logVm;
    //        desktop.MainWindow.DataContext = vm;


    //    }
    //}
    /// <summary>
    /// 设置model和view的关系
    /// </summary>
    private void MapViewModelSetting()
    {
        MapViewModel.AddMapViewMode(typeof(Page1Model), typeof(Page1));
        MapViewModel.AddMapViewMode(typeof(Page1Mode2), typeof(Page2));
        MapViewModel.AddMapViewMode(typeof(UserChatControlViewModel), typeof(UserChatControlView));
        MapViewModel.AddMapViewMode(typeof(ChatViewModel), typeof(ChatControlView));
        MapViewModel.AddMapViewMode(typeof(LoginViewModel), typeof(LoginlView));
        MapViewModel.AddMapViewMode(typeof(MainViewModel), typeof(MainView));
        MapViewModel.AddMapViewMode(typeof(AccountStorageViewModel), typeof(AccountStorageView));

    }
    //public override void OnFrameworkInitializationCompleted()
    //{
    //    BindingPlugins.DataValidators.RemoveAt(0);
    //    MapViewModelSetting();
    //    var collection = new ServiceCollection();
    //    collection.AddViewModel().AddView().AddService().AddDbService();

    //    ServiceProvider = collection.BuildServiceProvider();
    //    var vm = ServiceProvider.GetRequiredService<MainWindowModel>();
    //    var logVm = ServiceProvider.GetRequiredService<LoginViewModel>();

    //    if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
    //    {
    //        //程序启时动执行一次就行,设置雪花id
    //        SnowFlakeSingle.WorkId = 1; //从配置文件读取一定要不一样
    //        vm.CurrentPage = logVm;//设置为登录页面

    //        desktop.MainWindow = new MainWindow
    //        {



    //            DataContext = vm
    //        };

    //        //desktop.MainWindow = new LoginWindow
    //        //{


    //        //    DataContext = vm
    //        //};


    //    }
    //    else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
    //    {
    //        //程序启时动执行一次就行,设置雪花id
    //        SnowFlakeSingle.WorkId = 1; //从配置文件读取一定要不一样
    //        //SnowFlakeSingle.DatacenterId = 1; // 设置DatacenterId，取值范围0-31
    //        singleViewPlatform.MainView = new MainView()//主视图构造函数不能依赖注入，编译器会提示异常，但是能正常运行，不知道咋回事
    //        {
    //            DataContext = vm
    //        };

    //    }

    //    base.OnFrameworkInitializationCompleted();

    //}

    /// <summary>
    /// 添加模块
    /// </summary>
    /// <param name="moduleCatalog"></param>
    protected override void ConfigureModuleCatalog(IModuleCatalog moduleCatalog)
    {
      
        base.ConfigureModuleCatalog(moduleCatalog);
        moduleCatalog.AddModule<IMCoreModule>();
        moduleCatalog.AddModule<IMApplicationModule>();


    }
    protected override void InitializeModules()
    {
        base.InitializeModules();
    
    }
    ////依赖注入
    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        

        #region 页面注入
        //页面注入
        containerRegistry.Register<Page1>();
        containerRegistry.Register<Page2>();

        containerRegistry.RegisterSingleton<UserChatControlView>();//用户会话视图用单例


        containerRegistry.Register<ChatControlView>();//聊天视图模型瞬时，共享一个页面，虚拟号列表在大数据量快速切换下会崩溃

        containerRegistry.Register<SettingsWindow>();//设置页面用瞬时
        containerRegistry.Register<AccountStorageView>();
        containerRegistry.Register<AttachmentPreView>();
        containerRegistry.Register<ChatInputBoxView>();
        containerRegistry.Register<ConversationListView>();
        containerRegistry.Register<GroupMbControlView>();
        containerRegistry.Register<ImageMessageView>();
        containerRegistry.Register<LoginlView>();
        containerRegistry.Register<TextMessageView>();
        containerRegistry.Register<TopBorderControlView>();
        
        #endregion

        #region viewModel注入
        //主窗体model注入,单例
        containerRegistry.RegisterSingleton<MainWindowModel>();
        containerRegistry.Register<Page1Model>();

        containerRegistry.Register<Page1Mode2>();

        containerRegistry.RegisterSingleton<UserChatControlViewModel>();//用户会话模型用单例

        containerRegistry.RegisterSingleton<ChatViewModel>();//聊天视图模型用单例
        containerRegistry.RegisterSingleton<MainWindowModel>();//主窗口视图模型
        containerRegistry.Register<LoginViewModel>();//登录视图模型
        containerRegistry.Register<SettingsWindowModel>();//设置页面视图模型
        containerRegistry.Register<AccountStorageViewModel>();
        #endregion

        #region service注入
        containerRegistry.RegisterSingleton<INavigationService, NavigationService>();//单例，在桌面程序中，不干预的话，只会在应用程序关闭释放，用瞬时有内存溢出风险
        containerRegistry.Register<IUserAccountService, UserAccountService>();
        #endregion

        #region 当前登录用户信息注入
        containerRegistry.RegisterSingleton<IUserManager, UserManager>();
        #endregion
        #region 数据库注入
        //注入仓储
        containerRegistry.RegisterScoped(typeof(Repository<>));
        containerRegistry.RegisterScoped<ISqlSugarClient>(s =>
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

        #endregion


    }


    /// <summary>
    /// 返回主窗口
    /// </summary>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    protected override AvaloniaObject CreateShell()
    {

        var mainWindow = base.Container.Resolve<MainWindow>();
        return mainWindow;
    }
}
