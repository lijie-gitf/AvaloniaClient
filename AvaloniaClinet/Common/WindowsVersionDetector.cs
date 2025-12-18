using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Common
{
    public class WindowsVersionDetector
    {
        /// <summary>
        /// 判断是否为 Windows 系统
        /// </summary>
        public static bool IsWindows()
        {
            return Environment.OSVersion.Platform == PlatformID.Win32NT;
        }

        /// <summary>
        /// 获取 Windows 版本信息（不依赖外部 API）
        /// </summary>
        public static WindowsVersionInfo GetWindowsVersion()
        {
            if (!IsWindows())
            {
                return new WindowsVersionInfo
                {
                    IsWindows = false,
                    Major = 0,
                    Minor = 0,
                    Build = 0,
                    Version = WindowsVersion.NonWindows,
                    DisplayName = "非Windows系统"
                };
            }

            var osVersion = Environment.OSVersion.Version;
            var version = IdentifyWindowsVersion(osVersion.Major, osVersion.Minor, osVersion.Build);

            return new WindowsVersionInfo
            {
                IsWindows = true,
                Major = osVersion.Major,
                Minor = osVersion.Minor,
                Build = osVersion.Build,
                Revision = osVersion.Revision,
                Version = version,
                DisplayName = GetWindowsDisplayName(version, osVersion.Build),
                Is64Bit = Environment.Is64BitOperatingSystem
            };
        }

        private static WindowsVersion IdentifyWindowsVersion(int major, int minor, int build)
        {
            // Windows 版本映射表
            if (major == 10)
            {
                // Windows 11 的版本号从 22000 开始
                return build >= 22000 ? WindowsVersion.Windows11 : WindowsVersion.Windows10;
            }
            else if (major == 6)
            {
                return minor switch
                {
                    3 => WindowsVersion.Windows8_1,
                    2 => WindowsVersion.Windows8,
                    1 => WindowsVersion.Windows7,
                    0 => WindowsVersion.WindowsVista,
                    _ => WindowsVersion.Unknown
                };
            }
            else if (major == 5)
            {
                return minor switch
                {
                    2 => WindowsVersion.WindowsServer2003, // 也可能是 Windows XP x64
                    1 => WindowsVersion.WindowsXP,
                    0 => WindowsVersion.Windows2000,
                    _ => WindowsVersion.Unknown
                };
            }

            return WindowsVersion.Unknown;
        }

        private static string GetWindowsDisplayName(WindowsVersion version, int build)
        {
            return version switch
            {
                WindowsVersion.Windows11 => $"Windows 11 (Build {build})",
                WindowsVersion.Windows10 => $"Windows 10 (Build {build})",
                WindowsVersion.Windows8_1 => "Windows 8.1",
                WindowsVersion.Windows8 => "Windows 8",
                WindowsVersion.Windows7 => "Windows 7",
                WindowsVersion.WindowsVista => "Windows Vista",
                WindowsVersion.WindowsXP => "Windows XP",
                WindowsVersion.Windows2000 => "Windows 2000",
                WindowsVersion.WindowsServer2003 => "Windows Server 2003",
                _ => $"Windows {Environment.OSVersion.Version}"
            };
        }

        /// <summary>
        /// 检查是否支持特定功能
        /// </summary>
        public static bool SupportsFeature(WindowsFeature feature)
        {
            if (!IsWindows()) return false;

            var version = GetWindowsVersion();

            return feature switch
            {
                WindowsFeature.AcrylicBlur => version.Version >= WindowsVersion.Windows10,
                WindowsFeature.Mica => version.Version >= WindowsVersion.Windows11,
                WindowsFeature.Transparency => version.Version >= WindowsVersion.WindowsVista,
                WindowsFeature.DarkMode => version.Version >= WindowsVersion.Windows10 && version.Build >= 17763,
                WindowsFeature.RoundedCorners => version.Version >= WindowsVersion.Windows11,
                _ => false
            };
        }
    }

    /// <summary>
    /// Windows 版本枚举
    /// </summary>
    public enum WindowsVersion
    {
        NonWindows,
        Unknown,
        Windows2000,
        WindowsXP,
        WindowsServer2003,
        WindowsVista,
        Windows7,
        Windows8,
        Windows8_1,
        Windows10,
        Windows11
    }

    /// <summary>
    /// Windows 功能特性
    /// </summary>
    public enum WindowsFeature
    {
        AcrylicBlur,
        Mica,
        Transparency,
        DarkMode,
        RoundedCorners
    }

    /// <summary>
    /// Windows 版本信息
    /// </summary>
    public class WindowsVersionInfo
    {
        public bool IsWindows { get; set; }
        public int Major { get; set; }
        public int Minor { get; set; }
        public int Build { get; set; }
        public int Revision { get; set; }
        public WindowsVersion Version { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public bool Is64Bit { get; set; }

        public bool IsAtLeast(WindowsVersion minVersion)
            => Version >= minVersion;

        public override string ToString()
            => DisplayName;
    }
}
