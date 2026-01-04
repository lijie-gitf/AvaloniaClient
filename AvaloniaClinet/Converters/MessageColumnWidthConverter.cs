using Avalonia.Controls;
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
    /// 历史消息布局转换器
    /// </summary>
    public class MessageColumnWidthConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool  isSelf)
            { 
                // 1. 创建一个新的 ColumnDefinitions 集合
                var columnDefs = new ColumnDefinitions();
                if (isSelf)
                {
                    if (parameter?.ToString() == "1")
                    {
                        return new GridLength(0.3, GridUnitType.Star);
                    }
                    else {
                        return new GridLength(0.7, GridUnitType.Star);
                    }

                  
                }
                else {
                    if (parameter?.ToString() == "1")
                    {
                        return new GridLength(0.7, GridUnitType.Star);
                    }
                    else
                    {
                        return new GridLength(0.3, GridUnitType.Star);
                    }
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
