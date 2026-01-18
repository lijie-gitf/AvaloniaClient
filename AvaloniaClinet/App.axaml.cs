using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using AvaloniaClinet.Extensions;
using AvaloniaClinet.ViewModels;
using AvaloniaClinet.Views;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace AvaloniaClinet;

public partial class App : Application
{
    public static IServiceProvider? ServiceProvider { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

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
    public override void OnFrameworkInitializationCompleted()
    {
        BindingPlugins.DataValidators.RemoveAt(0);
        MapViewModelSetting();
        var collection = new ServiceCollection();
        collection.AddViewModel().AddView().AddService().AddDbService();
        ServiceProvider = collection.BuildServiceProvider();
        var vm = ServiceProvider.GetRequiredService<MainWindowModel>();
        var logVm = ServiceProvider.GetRequiredService<LoginViewModel>();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {

            vm.CurrentPage = logVm;//设置为登录页面

            desktop.MainWindow = new MainWindow
            {



                DataContext = vm
            };

            //desktop.MainWindow = new LoginWindow
            //{


            //    DataContext = vm
            //};


        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
    
            singleViewPlatform.MainView = new MainView()//主视图构造函数不能依赖注入，编译器会提示异常，但是能正常运行，不知道咋回事
            {
                DataContext = vm
            };

        }

        base.OnFrameworkInitializationCompleted();

    }
}
