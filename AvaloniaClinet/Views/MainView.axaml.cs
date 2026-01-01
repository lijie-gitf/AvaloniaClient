using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace AvaloniaClinet.Views;

public partial class MainView : UserControl
{

    readonly IServiceProvider _serviceProvider;
    public MainView(IServiceProvider serviceProvider )
    {
        _serviceProvider= serviceProvider;
        InitializeComponent();


    }

    private void Image_Tapped(object sender, TappedEventArgs e)
    {
        Console.WriteLine("图片点击");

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

        SettingsWindow window = _serviceProvider.GetRequiredService<SettingsWindow>() ;
     
        window.WindowStartupLocation= WindowStartupLocation.CenterOwner;
      
        var parentWindow= this.VisualRoot as Window;
        window.ShowDialog(parentWindow);

       
    }
}
