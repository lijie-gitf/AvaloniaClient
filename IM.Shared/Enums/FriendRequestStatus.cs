using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Shared.Enums
{
    public enum FriendRequestStatus
    {
        Pending = 0,    // 等待处理
        Accepted = 1,   // 已同意
        Rejected = 2,   // 已拒绝
        Expired = 3,    // 已过期
        Cancelled = 4   // 已取消 (发起者主动撤销)
    }
}
