using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Dto
{
    /// <summary>
    /// 获取需要托盘显示的好友申请
    /// </summary>
     public class MessagePopupFriendDto
    {

        public string Title { get; set; }


        /// <summary>
        /// 消息类型
        /// </summary>
        public MessageType MessageType { get; set; }
        /// <summary>
        /// 时间
        /// </summary>

        public DateTime Time { get; set; }

        /// <summary>
        /// 唯一业务id
        /// </summary>

        public string RequestId { get; set; }


        /// <summary>
        /// 申请人id
        /// </summary>

        public long FromUserId { get; set; }


        /// <summary>
        /// 备注
        /// </summary>


        public string Note { get; set; }
    }
}
