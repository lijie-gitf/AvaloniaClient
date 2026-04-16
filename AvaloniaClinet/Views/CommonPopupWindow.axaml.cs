using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using AvaloniaClinet.Common;
using Prism.Ioc;
using Prism.Navigation.Regions;
using System;
using System.Net.Sockets;

namespace AvaloniaClinet;

public partial class CommonPopupWindow : Window
{

    /// <summary>
    /// 公共弹窗
    /// </summary>
    public CommonPopupWindow()
    {
        InitializeComponent();
        IRegionManager regionManager = App.Current.Container.Resolve<IRegionManager>();
        var region = regionManager.CreateRegionManager();//创建一个新区域

  
        RegionManager.SetRegionManager(this, region);

    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (e.Source is Border)
        {
            var border = (Border)e.Source;
            if (border.Name == "top_border")
            {
                this.BeginMoveDrag(e);
            }

        }
    }
    private void CloseWindow(object sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is Window window)
        {
            window?.Close();
        }



       
    }

}