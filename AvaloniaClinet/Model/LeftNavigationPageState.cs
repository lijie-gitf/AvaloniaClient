using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Model
{
    public class LeftNavigationPageState
    {
        /// <summary>
        /// 是否选中聊天页面
        /// </summary>
        public bool IsChatPage { get; set; }

        /// <summary>
        /// 是否选中通讯录页面
        /// </summary>
        public bool IsAddressBook { get; set; }


        /// <summary>
        /// 是否选中邮件
        /// </summary>
        public bool IsEmailPage { get; set; }


        /// <summary>
        /// 是否选中文件页面
        /// </summary>
        public bool IsFilePage { get; set; }

    }
}
