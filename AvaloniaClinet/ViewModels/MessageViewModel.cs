using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public abstract class MessageViewModel : ViewModelBase
    {
        public DateTime Timestamp { get; set; }
        public string SenderName { get; set; }

        /// <summary>
        /// 是否自己发送的消息
        /// </summary>
        public bool IsSelf => true;
    }
}
