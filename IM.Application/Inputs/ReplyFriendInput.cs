using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Inputs
{
    /// <summary>
    /// 好友申请回复
    /// </summary>
    public class ReplyFriendInput
    {
        /// <summary>
        /// 业务id
        /// </summary>
        public string RequestId { get; set; }

        /// <summary>
        /// 来源
        /// </summary>
        public FriendRequestSource Source { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public FriendRequestStatus Status { get; set; }
    }
}
