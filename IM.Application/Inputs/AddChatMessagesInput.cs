using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Inputs
{
    /// <summary>
    /// 新增本地聊天消息
    /// </summary>
    public class AddChatMessagesInput
    {
       public string MessageId { get; set; }

       public string ConversationId { get; set; }

     public long SenderId { get; set; }

        public ChatMessageType Type { get; set; }

        public string Content { get; set; }

        public string ContentShort { get; set; }

        public MessageMetadata Metadata { get; set; }

        public long SentTime { get; set; }



    }
}
