using IM.Model.Entity;
using IM.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Model.Model
{
    // 用户信息快照 (避免联表查询)
    public class UserSnapshot
    {
        public long UserId { get; set; }
        public string? NickName { get; set; }
        public string? AvatarUrl { get; set; }
        public Gender Gender { get; set; }
        // 其他显示所需的基本信息
    }
}
