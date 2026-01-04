using Avalonia.Data.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet
{
    /// <summary>
    /// 消息内容列获取转换器
    /// </summary>
    public class MessageColumnIndexConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
     
            if (value is bool isSelf)
            {
                if (isSelf)
                {
                    return 1;
                }
                else {
                    return 0;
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
