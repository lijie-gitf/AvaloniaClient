using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Shared.Enums
{
    // 客户端专用枚举
    public enum SyncStatus
    {
        Synced = 1,         // 已同步
        PendingSync = 2,    // 待同步 (本地新建/修改)
        SyncFailed = 3,     // 同步失败
        Conflicted = 4      // 数据冲突
    }
}
