using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Dto
{
    /// <summary>
    /// 好友申请回执
    /// </summary>
    public class ApplyFriendAckDto
    {
        public string RequestId { get; set; }

        public long ServerTime { get; set; }

        public int Status { get; set; }
    }
}
