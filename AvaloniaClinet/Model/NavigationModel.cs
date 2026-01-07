using AvaloniaClinet.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Model
{
    /// <summary>
    /// 导航
    /// </summary>
    public class NavigationModel
    {
        public string Name { get; set; }


        public string Icon { get; set; }
        /// <summary>
        /// 导航页面对应的模型
        /// </summary>
        public Type NavigationPage { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 是否选择
        /// </summary>
        public bool IsSelect { get; set; }
    }
}
