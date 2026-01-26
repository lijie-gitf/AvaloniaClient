using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Dto
{
    /// <summary>
    /// 聊天消息基类
    /// </summary>
    public abstract class MessageBaseDto
    {
        /// <summary>
        /// 会话id
        /// </summary>
        public long ConversationId { get; set; }
        /// <summary>
        /// 发送时间
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.Now;


        public string SendUserId { get; set; }
        /// <summary>
        /// 接收
        /// </summary>
        public string ReceiveUserId { get; set; }
        /// <summary>
        /// 发送者
        /// </summary>
        public string SenderName { get; set; }



        /// <summary>
        /// 消息类型
        /// </summary>
        public MessageType Type { get; set; }

        /// <summary>
        /// 是否自己发送的消息
        /// </summary>
        public bool IsSelf { get; set; } = true;

        /// <summary>
        /// 内容
        /// </summary>
        public virtual object Content { get; set; }
    }
}
