using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Inputs
{
    public class ReplyFriendAckInput
    {
        public string RequestId { get; set; }

        public FriendRequestSource Source { get; set; }

        public FriendRequestStatus Status { get; set; }

        public string Notice { get; set; }

        public string ReplyMessage { get; set; }

        public long ServerTime { get; set; }
    }
}
