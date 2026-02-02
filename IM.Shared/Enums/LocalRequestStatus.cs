using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Shared.Enums
{

    public enum LocalRequestStatus
    {
        Normal = 1,         // 正常
        Sending = 2,        // 发送中 (新建申请)
        Updating = 3,       // 更新中 (撤回/重发)
        Failed = 4          // 操作失败
    }
}
