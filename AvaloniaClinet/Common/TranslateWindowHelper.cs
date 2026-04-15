using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Threading;
using AvaloniaClinet.ViewModels;
using AvaloniaClinet.Views;
using Prism.Ioc;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Common
{
    public static class TranslateWindowHelper
    {
        public static void TranslateToMainWindow()
        {
            Dispatcher.UIThread.Invoke(() =>
            {
                // 跳转到主界面
                if (App.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktopLifetime)
                {
                    var windows = desktopLifetime.Windows.ToList();
                    var window = App.Current.Container.Resolve<MainWindow>();
                    window.DataContext= App.Current.Container.Resolve<MainWindowModel>();

                    var _regionManager = App.Current.Container.Resolve<IRegionManager>();
                    desktopLifetime.MainWindow = window;
      
                    _regionManager.RegisterViewWithRegion(RegionNames.MainRegion, nameof(MainView));
                    window.Show();

                    foreach (var w in windows)
                    {
                        w.Close();
                        if (w is IDisposable disposable)
                            disposable.Dispose();
                    }
                }
            });
        }

        public static async Task TranslateToLoginWindow()
        {
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                if (App.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktopLifetime)
                {
                    var windows = desktopLifetime.Windows.ToList();
                    var window = App.Current.Container.Resolve<LoginWindow>();
                    desktopLifetime.MainWindow = window;

                    window.Show();

                    foreach (var wd in windows)
                    {
                        wd.Close();

                        if (wd is IDisposable disposable)
                            disposable.Dispose();
                    }
                }
            });
        }

        public static void ActivateMainWindow()
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow?.Activate();
                TopLevel.GetTopLevel(desktop.MainWindow)?.Focus();

            }
        }

        public static void CloseAllDialog()
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
              
            }
        }
    }
}
