using Avalonia.Data.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet
{
    // 消息状态显示转换器
    public class MessageStatusConverter: IValueConverter
    {
        public static MessageStatusConverter Instance { get; } = new MessageStatusConverter();
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value switch
            {
                MessageStatus.Sending => "发送中",
                MessageStatus.Sent => "已发送",
                MessageStatus.Delivered => "已送达",
                MessageStatus.Read => "已读",
                MessageStatus.Failed => "发送失败",
                _ => ""
            };
        }
     
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
