using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Common
{
    public static class WindowsTaskbarHelper
    {
        [DllImport("user32.dll")]
        private static extern bool FlashWindowEx(ref FLASHWINFO pwfi);

        [StructLayout(LayoutKind.Sequential)]
        private struct FLASHWINFO
        {
            public uint cbSize;
            public IntPtr hwnd;
            public uint dwFlags;
            public uint uCount;
            public uint dwTimeout;
        }

        private const uint FLASHW_STOP = 0;
        private const uint FLASHW_CAPTION = 1;
        private const uint FLASHW_TRAY = 2;
        private const uint FLASHW_ALL = 3;
        private const uint FLASHW_TIMER = 4;
        private const uint FLASHW_TIMERNOFG = 12;

        /// <summary>
        /// 让任务栏按钮闪烁（直到用户切换到该窗口）
        /// </summary>
        public static void FlashWindowUntilFocused(IntPtr hWnd)
        {
            if (!OperatingSystem.IsWindows()) return;

            var fInfo = new FLASHWINFO
            {
                cbSize = (uint)Marshal.SizeOf<FLASHWINFO>(),
                hwnd = hWnd,
                dwFlags = FLASHW_ALL | FLASHW_TIMERNOFG, // 闪烁标题栏 + 任务栏，且仅在窗口不在前台时生效
                uCount = uint.MaxValue, // 无限次，直到用户激活窗口
                dwTimeout = 0 // 使用系统默认频率
            };

            FlashWindowEx(ref fInfo);
        }

        /// <summary>
        /// 停止闪烁
        /// </summary>
        public static void StopFlashing(IntPtr hWnd)
        {
            if (!OperatingSystem.IsWindows()) return;

            var fInfo = new FLASHWINFO
            {
                cbSize = (uint)Marshal.SizeOf<FLASHWINFO>(),
                hwnd = hWnd,
                dwFlags = FLASHW_STOP,
                uCount = 0,
                dwTimeout = 0
            };

            FlashWindowEx(ref fInfo);
        }
    }
}
