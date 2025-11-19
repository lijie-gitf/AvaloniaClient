using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet
{
    /// <summary>
    /// 消息类型
    /// </summary>
    public enum MessageType
    {
        [Description("文本")]
        Text = 0,

        [Description("图片")]
        Image = 1,

        [Description("图文")]
        GraphicText
    }
}
