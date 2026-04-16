using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaClinet.Common;
using AvaloniaClinet.ViewModels;
using AvaloniaClinet.Views;
using Prism.Ioc;
using Prism.Navigation;
using Prism.Navigation.Regions;
using System;
using System.Threading.Tasks;

namespace AvaloniaClinet;

public partial class AccountStorageView : UserControl
{
    public AccountStorageView()
    {
        InitializeComponent();
    }

    private async void AvatarImg_Tapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {

        var window = App.Current.Container.Resolve<CommonPopupWindow>();
        if (!WindowHelper.OpenOrActivate<AvatarEditingView>(App.Current.Container))
        {
            window.Width = 280;
            window.Height = 335;
       
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel is Window root)
            {
                window.Loaded += (s, e) =>
                {

                    RegionManager.UpdateRegions();
                    var region = RegionManager.GetRegionManager(window);
                    window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                    var vm = this.DataContext as AccountStorageViewModel;
                    region.RequestNavigate(RegionNames.PopupRegion, nameof(AvatarEditingView), new NavigationParameters { { "AvatarUrl", vm.AvatarLocalPath } });
                };
                var result = await window.ShowDialog<string>(root);
                if (!string.IsNullOrEmpty(result))
                {
                    var viewModel = this.DataContext as AccountStorageViewModel;
                    viewModel.AvatarLocalPath = result;
                }
            }

          

        }

    }

    private void Cancel_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
       

        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is Window window)
        {
            window?.Close();
        }
     
    }

    private async void Save_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (this.DataContext is AccountStorageViewModel viewModel)
        {
          var bl=  await viewModel.UpdateUserInfoAsync();
         
        }

        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is Window window)
        {
            window.Close();
        }

     
    }
}