using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaClinet.ViewModels;
using AvaloniaClinet.Views;
using Prism.Ioc;

namespace AvaloniaClinet;

public partial class TopBorderControlView : UserControl
{
    public TopBorderControlView()
    {
        InitializeComponent();

    }
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        var mainWindow = this.VisualRoot as Window;
        if (mainWindow is LoginWindow window)
        {
            this.MaximizeButton.IsVisible = false;
            this.RestoreButton.IsVisible = false;
            topBorder.CornerRadius = new CornerRadius(10,10,0,0);

        }
        else {
            if (mainWindow.WindowState == WindowState.Normal)
            {
                this.MaximizeButton.IsVisible = true;
                this.RestoreButton.IsVisible = false;
                topBorder.CornerRadius = new CornerRadius(0, 10, 0, 0);
            }
            else
            {
                this.MaximizeButton.IsVisible = false;
                this.RestoreButton.IsVisible = true;
                topBorder.CornerRadius = new CornerRadius(0, 0, 0, 0);
            }
  
        }
    }
    private void ToggleMaximizeWindow(object sender, RoutedEventArgs e)
    {
        var window = this.VisualRoot as Window;
        if (window != null)
        {

            window.WindowState = window.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
            if (window.WindowState == WindowState.Normal)
            {
                this.MaximizeButton.IsVisible = true;
                this.RestoreButton.IsVisible = false;
                topBorder.CornerRadius = new CornerRadius(0, 10, 0, 0);
            }
            else {
                this.MaximizeButton.IsVisible = false;
                this.RestoreButton.IsVisible = true;
                topBorder.CornerRadius = new CornerRadius(0, 0, 0, 0);
            }
          
            var vm = window.DataContext as ViewModelBase;
            if (window is MainWindow)
            {
                var navigateView = ((MainWindow)window).navigateContent.Content;

                switch (navigateView)
                {
                    case MainView:
                        GlobalState.UpdateMainViewBorderCornerRadius(window.WindowState);
                        break;
                    default:
                        var model = ((Control)navigateView).DataContext;
                        if (model is ViewModelBase mainviewModel)
                        {
                            switch (window.WindowState)
                            {
                                case WindowState.Maximized:
                                    mainviewModel.BorderCornerRadius = new CornerRadius(0, 0, 0, 0);

                                    break;
                                default:
                                    mainviewModel.BorderCornerRadius = new CornerRadius(10, 10, 10, 10);
                                    break;
                            }
                        }
                        break;
                }
            }
            else{
                var navigateView = ((Window)window);
                var model = ((Control)navigateView).DataContext;
                if (model is ViewModelBase mainviewModel)
                {
                    switch (window.WindowState)
                    {
                        case WindowState.Maximized:
                            mainviewModel.BorderCornerRadius = new CornerRadius(0, 0, 0, 0);

                            break;
                        default:
                            mainviewModel.BorderCornerRadius = new CornerRadius(10, 10, 10, 10);
                            break;
                    }
                }
            }
         
       

           
            //switch (vm)
            //{
               
            //    case MainWindowModel manWindowmodel:
            //        switch (window.WindowState)
            //        {
            //            case WindowState.Maximized:

                            
            //                mainviewModel.BorderCornerRadius = new CornerRadius(0, 0, 0, 0);
            //                mainviewModel.RightBorderCornerRadius = new CornerRadius(0, 0, 0, 0);
            //                break;
            //            default:

            //                mainviewModel.BorderCornerRadius = new CornerRadius(10, 10, 10, 10);
            //                mainviewModel.RightBorderCornerRadius = new CornerRadius(10, 0, 0, 10);
            //                break;
            //        }

            //        //if (manWindowmodel.CurrentPage is MainViewModel mainviewModel)
            //        //{
            //        //    switch (window.WindowState)
            //        //    {
            //        //        case WindowState.Maximized:
            //        //            mainviewModel.BorderCornerRadius = new CornerRadius(0, 0, 0, 0);
            //        //            mainviewModel.RightBorderCornerRadius = new CornerRadius(0, 0, 0, 0);
            //        //            break;
            //        //        default:
            //        //            mainviewModel.BorderCornerRadius = new CornerRadius(10, 10, 10, 10);
            //        //            mainviewModel.RightBorderCornerRadius = new CornerRadius(10, 0, 0, 10);
            //        //            break;
            //        //    }
            //        //}
            //        //else if(manWindowmodel.CurrentPage is ViewModelBase pageModel)
            //        //{
                      
            //        //    switch (window.WindowState)
            //        //    {
            //        //        case WindowState.Maximized:
            //        //            pageModel.BorderCornerRadius = new CornerRadius(0, 0, 0, 0);

            //        //            break;
            //        //        default:
            //        //            pageModel.BorderCornerRadius = new CornerRadius(10, 10, 10, 10);
            //        //            break;
            //        //    }
            //        //}
            //        break;
            //    case SettingsWindowModel setting:
            //        switch (window.WindowState)
            //        {
            //            case WindowState.Maximized:
            //                vm.BorderCornerRadius = new CornerRadius(0, 0, 0, 0);

            //                break;
            //            default:
            //                vm.BorderCornerRadius = new CornerRadius(10, 10, 10, 10);
            //                break;
            //        }
            //        break;

            //}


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