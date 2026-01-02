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


            var vm = window.DataContext as ViewModelBase;

            switch (vm)
            {
                case MainWindowModel manWindowmodel:

             
                     if (manWindowmodel.CurrentPage is MainViewModel mainviewModel)
                    {
                        switch (window.WindowState)
                        {
                            case WindowState.Maximized:
                                mainviewModel.BorderCornerRadius = new CornerRadius(0, 0, 0, 0);
                                mainviewModel.RightBorderCornerRadius = new CornerRadius(0, 0, 0, 0);
                                break;
                            default:
                                mainviewModel.BorderCornerRadius = new CornerRadius(10, 10, 10, 10);
                                mainviewModel.RightBorderCornerRadius = new CornerRadius(10, 0, 0, 10);
                                break;
                        }
                    }
                    else if(manWindowmodel.CurrentPage is ViewModelBase pageModel)
                    {
                      
                        switch (window.WindowState)
                        {
                            case WindowState.Maximized:
                                pageModel.BorderCornerRadius = new CornerRadius(0, 0, 0, 0);

                                break;
                            default:
                                pageModel.BorderCornerRadius = new CornerRadius(10, 10, 10, 10);
                                break;
                        }
                    }
                    break;
                case SettingsWindowModel setting:
                    switch (window.WindowState)
                    {
                        case WindowState.Maximized:
                            vm.BorderCornerRadius = new CornerRadius(0, 0, 0, 0);

                            break;
                        default:
                            vm.BorderCornerRadius = new CornerRadius(10, 10, 10, 10);
                            break;
                    }
                    break;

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