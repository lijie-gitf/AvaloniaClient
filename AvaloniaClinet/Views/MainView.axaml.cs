using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using AvaloniaClinet.Common;
using AvaloniaClinet.ViewModels;
using IM.Core.Client;
using Microsoft.Extensions.DependencyInjection;
using Prism.Ioc;
using System;

namespace AvaloniaClinet.Views;

public partial class MainView : UserControl
{

    readonly IContainerProvider _containerProvider;
    public MainView()
    {
        //serviceProvider = serviceProvider;
        _containerProvider = App.Current.Container;
        InitializeComponent();


    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);


     
        //if (window.WindowState == WindowState.Maximized)
        //{
        //    var dataContext = this.DataContext as MainViewModel;
        //    dataContext.BorderCornerRadius = new CornerRadius(0, 0, 0, 0);
        //    dataContext.RightBorderCornerRadius = new CornerRadius(0, 0, 0, 0);
        //}
    }

    private void Image_Tapped(object sender, TappedEventArgs e)
    {
        Console.WriteLine("图片点击");
        SettingPopup.PlacementTarget = (Control)sender;
        SettingPopup.HorizontalOffset = 10;
        SettingPopup.VerticalOffset = 85;
        SettingPopup.IsOpen = true;
        // 处理点击逻辑
        // 例如，执行某个命令或进行页面导航
    }

    private void SettingMenuItem_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        //Popup popup = new Popup()
        //{
        //    PlacementTarget = this,
        //    Placement = PlacementMode.Center,
        //    IsOpen = false,
        //    Child = new SettingsView()
        //};

        //popup.IsOpen = true;


        if (WindowHelper.IsWindowOpen<SettingsWindow>())
        {
            var window = WindowHelper.GetWindow<SettingsWindow>();
            window.Activate();
        }
        else
        {
            SettingsWindow window = _containerProvider.Resolve<SettingsWindow>();
            var dataContext = App.Current.Container.Resolve<SettingsWindowModel>();
            window.DataContext= dataContext;
            window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
           
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel is Window parentWindow)
            {
                window.ShowDialog(parentWindow);
            }

          
        }



    }

    private void Exit_Click(object? sender, RoutedEventArgs e)
    {
        if (App.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktopLifetime)
        {
            var socketClient = App.Current.Container.Resolve<ISocketClient>();
            if (socketClient != null)
            {
                socketClient.Stop();
            }

            desktopLifetime.Shutdown();
        }
    }
}
