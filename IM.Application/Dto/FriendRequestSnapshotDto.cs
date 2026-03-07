using IM.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Dto
{
    /// <summary>
    /// 好友申请快照
    /// </summary>
    public class FriendRequestSnapshotDto
    {
        public long UserId { get; set; }
        public string? NickName { get; set; }
        public string? AvatarUrl { get; set; }
        public string GenderName { get; set; }

        public string Note { get; set; }
    }
}
