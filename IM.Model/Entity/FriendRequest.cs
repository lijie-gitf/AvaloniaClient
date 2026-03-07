using IM.Model.Model;
using IM.Shared.Enums;
using IM.Sqlsugar.Abstract;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Model.Entity
{

    [Tenant("Session")]
    public class FriendRequest : Entity<long>
    {
        // ===== 与服务端同步的字段 =====
        /// <summary>
        /// 服务端RequestId (同步锚点)
        /// </summary>
        [SugarColumn(Length = 64)]
        public string RequestId { get; set; } = string.Empty;

        public long FromUserId { get; set; }
        public long ToUserId { get; set; }
        public string? Note { get; set; }
        public IMChat.FriendRequestSource Source { get; set; }

        [SugarColumn(IsNullable = true)]
        public string? SourceInfo { get; set; }
        public IMChat.FriendRequestStatus Status { get; set; }
        [SugarColumn(IsNullable = true)]
        public string? RejectReason { get; set; }
        public DateTime RequestTime { get; set; }
        [SugarColumn(IsNullable = true)]
        public DateTime? HandleTime { get; set; }
        [SugarColumn(IsNullable = true)]
        public DateTime? ExpireTime { get; set; }
        public long Version { get; set; } = 1;

        // ===== 本地专用字段 =====
        /// <summary>
        /// 本地同步状态
        /// </summary>
        
        public SyncStatus SyncStatus { get; set; } = SyncStatus.Synced;

        /// <summary>
        /// 本地操作状态 (用于发送中、失败重试等)
        /// </summary>
        public LocalRequestStatus LocalStatus { get; set; } = LocalRequestStatus.Normal;

        /// <summary>
        /// 是否在本地已读 (与服务端IsReadByReceiver可能不同步)
        /// </summary>
        public bool IsReadLocally { get; set; } = false;

        /// <summary>
        /// 发起者用户信息快照 (避免每次显示都要查询用户表)
        /// </summary>
        [SugarColumn(IsJson = true, IsNullable = true)]
        public UserSnapshot? FromUserSnapshot { get; set; }

        /// <summary>
        /// 接收者用户信息快照 (用于"我发出的申请")
        /// </summary>
        [SugarColumn(IsJson = true, IsNullable = true)]
        public UserSnapshot? ToUserSnapshot { get; set; }

        /// <summary>
        /// 本地错误信息 (发送失败时存储)
        /// </summary>
        [SugarColumn(Length = 200, IsNullable = true)]
        public string? LocalErrorMessage { get; set; }

        /// <summary>
        /// 最后同步时间
        /// </summary>
        public DateTime LastSyncTime { get; set; } = DateTime.UtcNow;
    }
}
