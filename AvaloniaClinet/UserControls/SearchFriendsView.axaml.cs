using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Markup.Xaml;
using AvaloniaClinet.Common;
using Prism.Navigation.Regions;

namespace AvaloniaClinet;

public partial class SearchFriendsView : UserControl, INavigationAware
{
    private Window parntWindow;
    public SearchFriendsView()
    {
        InitializeComponent();
  
    }

    public bool IsNavigationTarget(NavigationContext navigationContext)
    {
        return false;
    }

    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
       
    }

    public void OnNavigatedTo(NavigationContext navigationContext)
    {
        parntWindow = navigationContext.Parameters.GetValue<Window>("pwin");
   
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
       var reiong= RegionManager.GetRegionManager(parntWindow);
        reiong.RequestNavigate(RegionNames.PopupRegion,nameof(UserRegisterView));
    }
}