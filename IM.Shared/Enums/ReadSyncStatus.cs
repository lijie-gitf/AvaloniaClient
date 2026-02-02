using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Shared.Enums
{
    public enum ReadSyncStatus
    {
        Synced = 1,       // 已同步到服务端
        Pending = 2,      // 待同步 (离线标记)
        Failed = 3        // 同步失败
    }
}
