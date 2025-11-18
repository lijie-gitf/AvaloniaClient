using Avalonia;
using Avalonia.Data.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet
{
    public class VisibilityToBorderThicknessConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // value是源属性（例如TriggerControl的IsVisible）
            if (value is bool isVisible)
            {
             
                return isVisible ? new Thickness(0, 1, 1, 0) : new CornerRadius(0, 0, 0, 0);
            }
            return new Thickness(0, 1, 1, 0);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
