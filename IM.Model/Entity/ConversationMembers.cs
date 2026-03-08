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

    /// <summary>
    /// 会话成员表
    /// </summary>
    [Tenant("Message")]
    public class ConversationMember:Entity<long>
    {
        /// <summary>
        /// 会话ID (对应 ServerConversations.ConversationId，使用之前确定的规则生成ID)
        /// </summary>

        public string ConversationId { get; set; } = string.Empty;

        /// <summary>
        /// 用户ID (对应 ServerUsers.Id)
        /// </summary>
        public long UserId { get; set; }

        // ===== 成员身份与权限 (权威来源) =====
        /// <summary>
        /// 成员角色
        /// </summary>
        public ConversationMemberRole Role { get; set; } = ConversationMemberRole.Member;

        /// <summary>
        /// 权限位掩码 (细粒度权限控制，如：发送消息、邀请他人、置顶消息等)
        /// </summary>
        public long Permissions { get; set; } = 0;

        // ===== 成员资料 (在会话内的展示) =====
        /// <summary>
        /// 在会话内的昵称/备注名 (优先于用户全局昵称显示)
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string? Alias { get; set; }

        /// <summary>
        /// 成员在会话内的自定义头像 (可选，为空则使用用户全局头像)
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string? CustomAvatar { get; set; }

        /// <summary>
        /// 头像服务器地址
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string ServerCustomAvatar { get; set; }

        // ===== 状态与管理 =====
        /// <summary>
        /// 成员状态
        /// </summary>
        public ConversationMemberStatus Status { get; set; } = ConversationMemberStatus.Normal;

        /// <summary>
        /// 禁言截止时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? MutedUntil { get; set; }

        /// <summary>
        /// 是否逻辑删除 (用于软删除，与Status配合)
        /// </summary>
        public bool IsDeleted { get; set; } = false;

        // ===== 同步与消息状态 =====
        /// <summary>
        /// 成员资料版本号 (Alias、Permissions等变更时递增，用于客户端增量同步)
        /// </summary>
        public long MemberVersion { get; set; } = 1;

        /// <summary>
        /// 最后确认读取的消息ID (用于已读回执和未读计数计算)
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public long? LastReadMessageId { get; set; }

        /// <summary>
        /// 最后读取消息的时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? LastReadTime { get; set; }

        // ===== 时间戳 =====
        /// <summary>
        /// 加入/邀请时间
        /// </summary>
        public DateTime JoinTime { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// 最后状态更新时间 (角色、昵称等变更时更新)
        /// </summary>
        public DateTime LastUpdatedTime { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// 退出/移除时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? LeaveTime { get; set; }
    }
}
