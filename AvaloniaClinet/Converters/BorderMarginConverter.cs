using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using AvaloniaClinet.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet
{
    public class BorderMarginConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var bl = value is WindowState.Maximized;
            if (bl)
            {
                return new Thickness(0, 0, 0, 0);
            }
            var version= WindowsVersionDetector.GetWindowsVersion();//判断是否是wind
            if (version.IsWindows && version.Version >= WindowsVersion.Windows11)
            {
                return new Thickness(0, 0, 0, 0);
            }
            return new Thickness(10, 10, 10, 10);

        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
