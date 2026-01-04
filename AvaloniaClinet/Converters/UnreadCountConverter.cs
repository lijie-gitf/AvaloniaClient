using Avalonia.Data.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Converters
{
    /// <summary>
    /// 未读数量转换器
    /// </summary>
    public class UnreadCountConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var bl = value is int;
            if (bl) 
            {
                var ureadCount = (int)value;
                if (ureadCount > 99)
                {
                    return "99+";
                }
            }
            return value;

        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
