using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Shared.Enums
{
    /// <summary>
    /// 会话成员角色
    /// </summary>
    public enum ConversationMemberRole
    {
        [Description("普通成员")]
        Member = 0,
        [Description("管理员")]
        Admin = 1,
        [Description("群组")]// (单聊中此角色无意义)
        Owner
    }
}
