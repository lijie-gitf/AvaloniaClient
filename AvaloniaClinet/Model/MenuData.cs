using Avalonia.Interactivity;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace AvaloniaClinet.Model
{
    public class MenuData
    {
        public string Header { get; set; } = string.Empty;
        public object? Icon { get; set; } // 可以是 SymbolIcon、PathIcon、Image 等
        public ICommand? Command { get; set; }
        public object? CommandParameter { get; set; }
        public ObservableCollection<MenuData>? Children { get; set; }

        //点击事件
        public EventHandler<RoutedEventArgs>? Click { get; set; }

        /// <summary>
        /// 是否禁用菜单项
        /// </summary>
        public bool IsEnabled { get; set; } = true;
    }
}
