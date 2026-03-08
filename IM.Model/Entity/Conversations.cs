using IM.Sqlsugar.Abstract;
using IMChat;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Model.Entity
{
    [Tenant("Session")]
    public class Test : Entity<long>
    { 
       public string Name { get; set; }
    }
    /// <summary>
    /// 会话表
    /// </summary>
    [Tenant("Message")]
    public class Conversations : Entity<long>
    {
        /// <summary>
        /// 会话唯一标识
        /// </summary>
        public string ConversationId { get; set; }

        /// <summary>
        /// '会话类型：1-单聊，2-群聊
        /// </summary>
        public ConversationType Type { get; set; }
        /// <summary>
        /// 会话名称
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string Name { get; set; }

        /// <summary>
        /// 会话头像
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string AvatarUrl { get; set; }

        /// <summary>
        /// 创建者id
        /// </summary>
        public long CreatorId { get; set; }

        /// <summary>
        /// 最大成员数
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int MaxMembers { get; set; }


        /// <summary>
        /// 是否全员禁言
        /// </summary>

        public bool IsMuted { get; set; } = false;

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDeleted { get; set; } = false;

        /// <summary>
        /// 最后一条消息id
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public long? LastMessageId { get; set; }

        /// <summary>
        /// 最后一条消息时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? LastMessageTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }



        /// <summary>
        /// 更新时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// 导航属性，对应的成员
        /// </summary>
        [Navigate(NavigateType.OneToMany, nameof(IM.Model.Entity.ConversationMember.ConversationId))]
        public List<ConversationMember> ConversationMembers { get; set; }

        /// <summary>
        /// 导航属性，对应的消息
        /// </summary>
        [Navigate(NavigateType.OneToMany, nameof(IM.Model.Entity.Messages.ConversationId))]
        public List<Messages> Messages { get; set; }
    }
}
