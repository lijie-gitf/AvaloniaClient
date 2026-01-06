using Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.CustControls
{
    /// <summary>
    /// 测试继承基础控件的自定义控件
    /// </summary>
    public class TestTextBox:TextBox
    {
        protected override Type StyleKeyOverride => typeof(TextBox);
    }
}
