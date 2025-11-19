using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using AvaloniaClinet.ViewModels;

namespace AvaloniaClinet;

public partial class TopBorderControlView : UserControl
{
    public TopBorderControlView()
    {
        InitializeComponent();
    
    }

    private void ToggleMaximizeWindow(object sender, RoutedEventArgs e)
    {
        var window=this.VisualRoot as Window;
        if (window != null)
        {
           
            window.WindowState = window.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;

            var vm = window.DataContext as MainViewModel;
            if (vm != null)
            {
                switch (window.WindowState)
                {
                    case WindowState.Maximized:
                        vm.BorderCornerRadius = new CornerRadius(0,0,0,0);
                        vm.RightBorderCornerRadius = new CornerRadius(0, 0, 0, 0);
                        break;
                    default:
                        vm.BorderCornerRadius = new CornerRadius(10, 10, 10, 10);
                        vm.RightBorderCornerRadius = new CornerRadius(10, 0, 0, 10);
                        break;
                }
        }
           
        }
    }
    private void ToggleMinWindow(object sender, RoutedEventArgs e)
    {
        var window = this.VisualRoot as Window;
        if (window != null)
        {
            window.WindowState =WindowState.Minimized;
        }
    }
    private void CloseWindow(object sender, RoutedEventArgs e)
    {
        var window = this.VisualRoot as Window;
        window?.Close();
    }

   
}