using IM.Sqlsugar.Abstract;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Model.Entity
{
   
    public enum FriendRequestStatus
    {
        Pending = 0,    // 等待处理
        Accepted = 1,   // 已同意
        Rejected = 2,   // 已拒绝
        Expired = 3,    // 已过期
        Cancelled = 4   // 已取消 (发起者主动撤销)
    }

    public enum FriendRequestSource
    {
        Search = 0,         // 搜索添加
        QRCode = 1,         // 扫码添加
        GroupChat = 2,      // 群聊添加
        PhoneContact = 3,   // 手机联系人
        Recommend = 4,      // 系统推荐
        CardSharing = 5     // 名片分享
    }

    // 元数据结构
    public class FriendRequestMetadata
    {
        public string? InitialGreeting { get; set; }    // 打招呼短语模板ID
        public Dictionary<string, object>? Extras { get; set; } // 自定义扩展
    }

    // 客户端专用枚举
    public enum SyncStatus
    {
        Synced = 1,         // 已同步
        PendingSync = 2,    // 待同步 (本地新建/修改)
        SyncFailed = 3,     // 同步失败
        Conflicted = 4      // 数据冲突
    }

    public enum LocalRequestStatus
    {
        Normal = 1,         // 正常
        Sending = 2,        // 发送中 (新建申请)
        Updating = 3,       // 更新中 (撤回/重发)
        Failed = 4          // 操作失败
    }

    // 用户信息快照 (避免联表查询)
    public class UserSnapshot
    {
        public long UserId { get; set; }
        public string? NickName { get; set; }
        public string? AvatarUrl { get; set; }
        public Gender Gender { get; set; }
        // 其他显示所需的基本信息
    }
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
        public FriendRequestSource Source { get; set; }
        public string? SourceInfo { get; set; }
        public FriendRequestStatus Status { get; set; }
        public string? RejectReason { get; set; }
        public DateTime RequestTime { get; set; }
        public DateTime? HandleTime { get; set; }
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
