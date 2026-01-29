using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Converters
{
    internal class OtherWindowCornerRadiusConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is WindowState windowState)
            {
                switch (windowState)
                { 
                 case WindowState.Normal:
                        return new CornerRadius(10, 10, 10, 10);
                    case WindowState.Maximized:
                        return new CornerRadius(0, 0, 0, 0);
                    default:
                        return new CornerRadius(10, 10, 10, 10);
                }
            }
            return new CornerRadius(10, 10, 10, 10);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
