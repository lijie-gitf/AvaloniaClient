using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Inputs
{
    /// <summary>
    /// 好友申请参数
    /// </summary>
    public class ApplyFriendInput
    {
        public string RequestId { get; set; }
        /// <summary>
        /// 申请人id
        /// </summary>
        public long FromUserId { get; set; }

        /// <summary>
        /// 好友id
        /// </summary>
        public long ToUserId { get; set; }
     
        /// <summary>
        /// 申请内容
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public FriendRequestStatus Status { get; set; }

        /// <summary>
        /// 来源
        /// </summary>
        public FriendRequestSource Source { get; set; }

    }
}
