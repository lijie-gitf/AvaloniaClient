using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet
{
    public class SelfMessageBackgroundConverter : IValueConverter
    {
        public static SelfMessageBackgroundConverter Instance { get; } = new SelfMessageBackgroundConverter();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isSelf)
            {
                // 根据主题调整颜色
                return isSelf ?
                    new SolidColorBrush(Color.FromRgb(204, 228, 255)) : // 蓝色背景（自己）
                    new SolidColorBrush(Color.FromRgb(240, 240, 240)); // 灰色背景（对方）
            }
            return new SolidColorBrush(Color.FromRgb(240, 240, 240));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
