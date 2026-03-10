using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Inputs
{
    public class ChatMessageInput
    {
        /// <summary>
        /// 发送时间
        /// </summary>
        public long Timestamp { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        public long MessageId { get; set; }

        /// <summary>
        /// 发送者
        /// </summary>
        public string SenderName { get; set; }


        /// <summary>
        /// 消息类型
        /// </summary>
        public MessageType Type { get; set; }

        public MessageMetadata Metadata { get; set; }


    }

    public class TextMessageInput : ChatMessageInput
    {
        public string Text { get; set; }
    }
}
