using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Shared.Enums
{
    /// <summary>
    /// 会话成员状态
    /// </summary>
    public enum ConversationMemberStatus
    {
        [Description("正常")]
        Normal = 0,// 正常
        [Description("被禁言")]
        Muted = 1,         // 被禁言 (由MutedUntil控制时间)
        [Description("被踢出")]
        Kicked = 2,        // 被踢出
        [Description("主动退出")]
        Left = 3,          // 主动退出
        [Description("等待入群确认")]
        Pending = 4        // 等待入群确认 (当群聊开启邀请验证时)
    }
}
