using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Media.Fonts;
using AvaloniaClinet.Extensions;
using AvaloniaClinet.Service;
using AvaloniaClinet.ViewModels;
using AvaloniaClinet.Views;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace AvaloniaClinet;

public partial class App : Application
{
 
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        BindingPlugins.DataValidators.RemoveAt(0);

        var collection = new ServiceCollection();
        collection.AddViewModel();
        var ServiceProvider = collection.BuildServiceProvider();
        var vm = ServiceProvider.GetRequiredService<MainViewModel>();
        
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {


            desktop.MainWindow = new MainWindow
            {


                DataContext = vm
            };
            var mainView= desktop.MainWindow.FindControl<UserControl>("MainView");
            vm.ContentControl = mainView.FindControl<ContentControl>("MainContent");


        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = new MainView
            {
                DataContext = vm
            };
            vm.ContentControl = singleViewPlatform.MainView.FindControl<ContentControl>("MainContent");
        }
    
        base.OnFrameworkInitializationCompleted();

    }
}
