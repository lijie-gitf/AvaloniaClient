using Avalonia.Data.Converters;
using Avalonia.Layout;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet
{
    // 消息对齐转换器
    public class SelfMessageAlignmentConverter : IValueConverter
    {
        public static SelfMessageAlignmentConverter Instance { get; } = new SelfMessageAlignmentConverter();
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is bool isSelf && isSelf ? HorizontalAlignment.Right : HorizontalAlignment.Left;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
