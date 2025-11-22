using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public abstract class MessageViewModel : ViewModelBase
    {
        /// <summary>
        /// 发送时间
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.Now;

        /// <summary>
        /// 发送者
        /// </summary>
        public string SenderName { get; set; }


        /// <summary>
        /// 消息发送状态
        /// </summary>
        public MessageStatus Status { get; set; }

        /// <summary>
        /// 消息类型
        /// </summary>
        public MessageType Type { get; set; }

        /// <summary>
        /// 是否自己发送的消息
        /// </summary>
        public bool IsSelf { get; set; }= true;
    }
}
