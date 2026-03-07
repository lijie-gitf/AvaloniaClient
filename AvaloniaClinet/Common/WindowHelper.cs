using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Prism.Ioc;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Common
{
    public static class WindowHelper
    {
        public static bool IsWindowOpen<T>() where T : Window
        {
            var windows = (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Windows;
            return windows.OfType<T>().Any() == true;
        }

        public static Window GetWindow<T>() where T : Window
        {
            var windows = (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Windows;
            return windows.OfType<T>().FirstOrDefault();
        }
        public static Window GetOpeenActivate<TView>(IContainerProvider container)
        where TView : Control // 建议定义 IView 标记接口，或直接用 UserControl
        {
            var windowType = typeof(CommonPopupWindow);
            var targetType = typeof(TView);

            // 获取所有已打开的 CommonPopupWindow
            var openWindows = (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
                ?.Windows
                .OfType<CommonPopupWindow>()
                .ToList();
            if (openWindows != null)
            {
                foreach (var win in openWindows)
                {
                    // 获取该窗口的 RegionManager
                    var rm = RegionManager.GetRegionManager(win);
                    if (rm == null) continue;

                    // 检查 PopupRegion 中是否已有目标视图
                    var region = rm.Regions[RegionNames.PopupRegion];
                    if (region?.ActiveViews.OfType<TView>().Any() == true)
                    {
                        return win;
                    }
                }

            }
            else
            {
                return null;
            }
            return null;

        }
        public static bool OpenOrActivate<TView>(IContainerProvider container)
         where TView : Control // 建议定义 IView 标记接口，或直接用 UserControl
        {
            var windowType = typeof(CommonPopupWindow);
            var targetType = typeof(TView);

            // 获取所有已打开的 CommonPopupWindow
            var openWindows = (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
                ?.Windows
                .OfType<CommonPopupWindow>()
                .ToList();
            if (openWindows != null)
            {
                foreach (var win in openWindows)
                {
                    // 获取该窗口的 RegionManager
                    var rm = RegionManager.GetRegionManager(win);
                    if (rm == null) continue;

                    // 检查 PopupRegion 中是否已有目标视图
                    var region = rm.Regions[RegionNames.PopupRegion];
                    if (region?.ActiveViews.OfType<TView>().Any() == true)
                    {
                        // 找到了！激活窗口
                        win.Activate();
                        return true;
                    }
                }

            }
            else {
                return false;
            }
            return false;

        }
    }
}
