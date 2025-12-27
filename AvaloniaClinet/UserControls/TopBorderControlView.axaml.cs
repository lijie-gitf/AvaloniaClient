using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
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
        var window = this.VisualRoot as Window;
        if (window != null)
        {

            window.WindowState = window.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;

            var vm = window.DataContext as MainWindowModel;
            if (vm.CurrentPage is LoginViewModel)
            {
                var mainViewModel = vm.CurrentPage as LoginViewModel;
                switch (window.WindowState)
                {
                    case WindowState.Maximized:
                        mainViewModel.BorderCornerRadius = new CornerRadius(0, 0, 0, 0);
                       
                        break;
                    default:
                        mainViewModel.BorderCornerRadius = new CornerRadius(10, 10, 10, 10);
                        break;
                }
            }
            else if (vm.CurrentPage is MainViewModel)
            {
                var mainViewModel = vm.CurrentPage as MainViewModel;
                switch (window.WindowState)
                {
                    case WindowState.Maximized:
                        mainViewModel.BorderCornerRadius = new CornerRadius(0, 0, 0, 0);
                        mainViewModel.RightBorderCornerRadius = new CornerRadius(0, 0, 0, 0);
                        break;
                    default:
                        mainViewModel.BorderCornerRadius = new CornerRadius(10, 10, 10, 10);
                        mainViewModel.RightBorderCornerRadius = new CornerRadius(10, 0, 0, 10);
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
            window.WindowState = WindowState.Minimized;
        }
    }
    private void CloseWindow(object sender, RoutedEventArgs e)
    {
        var window = this.VisualRoot as Window;
        window?.Close();
    }


}