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
    internal class VisibilityToCornerRadiusConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // value是源属性（例如TriggerControl的IsVisible）
            if (value is bool isVisible)
            {
                // 根据业务逻辑返回不同的CornerRadius
                // 例如，当控件隐藏时使用更大的圆角
                return isVisible ? new CornerRadius(0,0,0,0) : new CornerRadius(0,10,10,0);
            }

            // 如果绑定源不是预期的bool类型，返回一个默认的圆角
            return new CornerRadius(10,10,10,10);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
