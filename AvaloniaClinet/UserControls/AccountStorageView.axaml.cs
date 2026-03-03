using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaClinet.Common;
using AvaloniaClinet.Views;
using Prism.Ioc;
using Prism.Navigation;
using Prism.Navigation.Regions;

namespace AvaloniaClinet;

public partial class AccountStorageView : UserControl
{
    public AccountStorageView()
    {
        InitializeComponent();
    }

    private void AvatarImg_Tapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {

        var window = App.Current.Container.Resolve<CommonPopupWindow>();
        if (!WindowHelper.OpenOrActivate<AvatarEditingView>(App.Current.Container))
        {
            window.Width = 280;
            window.Height = 335;
            window.Show();
            window.Loaded += (s, e) =>
            {

                RegionManager.UpdateRegions();
                var region = RegionManager.GetRegionManager(window);
                window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                region.RequestNavigate(RegionNames.PopupRegion, nameof(AvatarEditingView), new NavigationParameters { { "AvatarUrl", "D:\\【气泡案例】QQ聊天气泡框\\test.png" } });
            };

        }
   
    }
}