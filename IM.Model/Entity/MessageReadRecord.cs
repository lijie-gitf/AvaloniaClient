using IM.Sqlsugar.Abstract;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Model.Entity
{
    public enum ReadSyncStatus
    {
        Synced = 1,       // 已同步到服务端
        Pending = 2,      // 待同步 (离线标记)
        Failed = 3        // 同步失败
    }
    public class MessageReadRecord : Entity<long>
    {
        /// <summary>
        /// 对应的服务端消息ID
        /// </summary>
        public long MessageId { get; set; }

        /// <summary>
        /// 会话ID
        /// </summary>
        public string ConversationId { get; set; } = string.Empty;

        /// <summary>
        /// 用户ID (通常是当前用户自己)
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 本地标记已读时间
        /// </summary>
        public DateTime LocalReadTime { get; set; }

        /// <summary>
        /// 同步状态
        /// </summary>
        public ReadSyncStatus SyncStatus { get; set; } = ReadSyncStatus.Pending;

        /// <summary>
        /// 服务端已读时间 (同步后更新)
        /// </summary>
      
        public DateTime? ServerReadTime { get; set; }

        /// <summary>
        /// 最后同步尝试时间
        /// </summary>

        public DateTime? LastSyncAttempt { get; set; }
    }
}
