using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Dto
{
    /// <summary>
    /// 托盘事件
    /// </summary>
    public class TrayIconMessageDto
    {
        public string ConversationId { get; set; }
        public string Title { get; set; }

        public string Message { get; set; }

        /// <summary>
        /// 消息类型
        /// </summary>
        public MessageType MessageType { get; set; }
        public DateTime Time { get; set; }

        /// <summary>
        /// 唯一业务id
        /// </summary>

        public string RequestId { get; set; }


        /// <summary>
        /// 申请人id
        /// </summary>

        public long FromUserId { get; set; }



    }
}
