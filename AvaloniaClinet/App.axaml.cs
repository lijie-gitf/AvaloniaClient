using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using Avalonia.Threading;
using AvaloniaClinet.Common;
using AvaloniaClinet.Const;
using AvaloniaClinet.Extensions;
using AvaloniaClinet.Manager;
using AvaloniaClinet.Model;
using AvaloniaClinet.Service;
using AvaloniaClinet.ViewModels;
using AvaloniaClinet.Views;
using Example;
using IM.Application;
using IM.Application.Events;
using IM.Application.IManager;
using IM.Application.IServices;
using IM.Application.Publishers;
using IM.Application.Services;
using IM.Core;
using IM.Core.Client;
using IM.Core.Config;
using IM.Sqlsugar.Db;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Primitives;
using Microsoft.Identity.Client;
using Microsoft.Win32;
using Prism.DryIoc;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Mvvm;
using Prism.Navigation.Regions;
using ReactiveUI;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace AvaloniaClinet;

public partial class App : PrismApplication
{
    public new static PrismApplication Current => (PrismApplication)Application.Current;
    private CancellationTokenSource? _blinkCts;
    TrayIcon trayIcon;
    private bool _isBlinking = false;
    private WindowIcon _normalIcon = new WindowIcon(AssetLoader.Open(new Uri("avares://AvaloniaClinet/Assets/avalonia-logo.ico")));
    private WindowIcon _alertIcon = new WindowIcon(AssetLoader.Open(new Uri("avares://AvaloniaClinet/Assets/Icons/selectmessage.png"))); 
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
       
        base.Initialize();
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        var regionManager = Container.Resolve<IRegionManager>();


        regionManager.RegisterViewWithRegion(RegionNames.LoginRegion, nameof(LoginlView));
        regionManager.RegisterViewWithRegion(RegionNames.MainRegion, nameof(MainView));
        //regionManager.RequestNavigate(RegionNames.LoginRegion,nameof(LoginlView));

    }

    protected override void InitializeShell(AvaloniaObject shell)
    {
        base.InitializeShell(shell);
        MapViewModelSetting();
        // 显示主窗口（Avalonia 特有）
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            //托盘图标
            trayIcon = new TrayIcon() { 
             Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://AvaloniaClinet/Assets/avalonia-logo.ico"))),
                ToolTipText = "Avalonia Tray Icon ToolTip"
            };
            trayIcon.Menu = new NativeMenu
            {
                Items =
                {
                    new NativeMenuItem("打开主窗口") {Command  = ReactiveCommand.Create(ShowWindow_Click) },
                    new NativeMenuItem("退出") { Command =  ReactiveCommand.Create(Exit_Click)  }
                }
            };
            trayIcon.Clicked += TrayIcon_Clicked;
            var publisher = Container.Resolve<IChatMessagePublisher>();
            publisher.SubscribeTrayIconMessage(ShowNewMessagesNotificationAsync);//订阅托盘事件

        var vm = Container.Resolve<LoginWindowModel>();
            desktop.MainWindow = (Window)shell;
            desktop.MainWindow.Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://AvaloniaClinet/Assets/avalonia-logo.ico")));
            desktop.ShutdownRequested += OnShutdownRequested;
            desktop.MainWindow.DataContext = vm;
           
        }
    }





    /// <summary>
    /// 设置model和view的关系，以数据驱动的视图映射写在这里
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
        var services = new ServiceCollection();

        // 添加 HttpClient 工厂服务
        services.AddHttpClient();

        services.AddHttpClient("IM_ServerClient", client =>
        {
            client.BaseAddress = new Uri(AppSettings.IM_ServerClient.BaseAddress);
        });
        var serviceProvider = services.BuildServiceProvider();

        containerRegistry.RegisterInstance<IHttpClientFactory>(serviceProvider.GetRequiredService<IHttpClientFactory>());

        //containerRegistry.RegisterSingleton<ConfigManger>();
        #region 页面注入
        //页面注入
        containerRegistry.Register<Page1>();
        containerRegistry.Register<Page2>();

        containerRegistry.RegisterSingleton<UserChatControlView>();//用户会话视图用单例

        containerRegistry.RegisterSingleton<MainView>();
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
        containerRegistry.RegisterSingleton<LoginWindow>();
        
        #endregion

        #region viewModel注入
        //主窗体model注入,单例
        containerRegistry.RegisterSingleton<MainWindowModel>();
        containerRegistry.Register<Page1Model>();
        containerRegistry.Register<LoginWindowModel>();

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
        containerRegistry.Register<IChatService, ChatService>();
        #endregion

        #region 当前登录用户信息注入
        containerRegistry.RegisterSingleton<IUserManager, UserManager>();
        containerRegistry.RegisterSingleton<IChatMessagePublisher, ChatMessagePublisher>();
        #endregion
        #region 数据库注入
        //注入仓储
        containerRegistry.RegisterScoped(typeof(Repository<>));
        containerRegistry.RegisterScoped<ISqlSugarClient>(s =>
        {

            //var connectionString = $" {Path.Combine(Directory.GetCurrentDirectory(), UserInfo.CurrentUser.UserId.ToString(), "IM.db")}";
          
            SqlSugarClient sqlSugar = new SqlSugarClient(new List<ConnectionConfig>
                {
                  new ConnectionConfig{
                    DbType = SqlSugar.DbType.Sqlite,
                    ConfigId="Message",//消息相关db
                    ConnectionString=string.Format(ConnectionString.MessageConnectionString, UserInfo.CurrentUser.UserId.ToString()),
                    //ConnectionString=string.Format(ConnectionString.MessageConnectionString, "0"),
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

        #region  导航页面注入
        containerRegistry.RegisterForNavigation<MainView, MainViewModel>(nameof(MainView));
        containerRegistry.RegisterForNavigation<LoginlView, LoginViewModel>(nameof(LoginlView));
        containerRegistry.RegisterForNavigation<UserRegisterView, UserRegisterViewModel>(nameof(UserRegisterView));
        #endregion


    }

    protected override void ConfigureViewModelLocator()
    {
        base.ConfigureViewModelLocator();

        //自定义映射view-model,RegisterViewWithRegion使用，如果命名不按规则来就要映射
        ViewModelLocationProvider.Register<LoginlView, LoginViewModel>();
        ViewModelLocationProvider.Register<LoginWindow, LoginWindowModel>();
        ViewModelLocationProvider.Register<UserRegisterView, UserRegisterViewModel>();
    }


    /// <summary>
    /// 返回主窗口
    /// </summary>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    protected override AvaloniaObject CreateShell()
    {

        var mainWindow = base.Container.Resolve<LoginWindow>();
        return mainWindow;
    }
    private void OnShutdownRequested(object? sender, ShutdownRequestedEventArgs e)
    {
        // 在这里执行退出前的逻辑，例如保存数据、弹出确认对话框等
        //获取socket连接，主动断开
        var socketClient = base.Container.Resolve<ISocketClient>();
        if (socketClient != null)
        {
            socketClient.Stop();
        }


    }

    /// <summary>
    /// 显示窗口
    /// </summary>
    private void ShowWindow_Click()
    {

        if (App.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktopLifetime)
        {
  
            var window = (Window)desktopLifetime.MainWindow!;
           
            if (window is LoginWindow)
            {
                window.WindowState = WindowState.Normal;
            }
            else {
                window.WindowState = GlobalState.Instance.LastWindowStateBeforeMinimized;
            }
            window?.Show();

            window.Topmost = true;
            window.Topmost = false;
        }
    }
  
    /// <summary>
    /// 退出
    /// </summary>
    private void Exit_Click()
    {
        if (App.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktopLifetime)
        {
            var socketClient = base.Container.Resolve<ISocketClient>();
            if (socketClient != null)
            {
                socketClient.Stop();
            }

            desktopLifetime.Shutdown();
        }
    }

    /// <summary>
    /// 对外暴露：显示新消息通知
    /// </summary>
    public Task ShowNewMessagesNotificationAsync(object obj, TrayIconMessageEventArgs eventArgs)
    {
        if (trayIcon == null) return Task.CompletedTask;

        // 可选：更新 Tooltip
        Dispatcher.UIThread.Invoke(() =>
        {
            trayIcon.ToolTipText = $"{eventArgs.Data.Title},你有未读消息,最新消息{eventArgs.Data.Message}";
        });

        

        // 弹出系统通知
     

        // 同时启动图标闪烁（参考之前实现）
        StartBlinking();
        return Task.CompletedTask;
    }
    /// <summary>
    /// 开启闪烁
    /// </summary>
    protected void StartBlinking()
    {
        if (_isBlinking || trayIcon == null || _normalIcon == null || _alertIcon == null)
            return;

        _isBlinking = true;
        _blinkCts = new CancellationTokenSource();

        
        _ = Task.Run(async () =>
        {
            bool useAlert = true;
            while (!_blinkCts.Token.IsCancellationRequested)
            {
                try
                {
                    await Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        trayIcon.Icon= useAlert? _alertIcon:_normalIcon;
                    });

                    useAlert = !useAlert;
                    await Task.Delay(800, _blinkCts.Token); // 闪烁间隔
                }
                catch (OperationCanceledException) { break; }
            }

            // 退出时恢复为 normal 图标
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                trayIcon!.Icon = _normalIcon!;
                // 可选：更新 Tooltip
                Dispatcher.UIThread.Invoke(() =>
                {
                    trayIcon.ToolTipText = $"";
                });

            });
        }, _blinkCts.Token);
    }

    /// <summary>
    /// 点击闪烁
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TrayIcon_Clicked(object? sender, EventArgs e)
    {
        _isBlinking = false;
        _blinkCts?.Cancel();
        _blinkCts?.Dispose();
        _blinkCts = null;

    }

}
