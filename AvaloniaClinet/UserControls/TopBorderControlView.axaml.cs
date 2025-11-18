using Avalonia;
using Avalonia.Controls;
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