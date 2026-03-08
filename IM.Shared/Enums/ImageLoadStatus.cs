using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Shared.Enums
{
    public enum ImageLoadStatus
    {
        Pending,                // 等待加载
        Loading,                // 加载中
        Loaded,                  // 加载成功
        CompletedWithDefault,    // 使用默认头像
        Failed                   // 加载失败
    }
}
