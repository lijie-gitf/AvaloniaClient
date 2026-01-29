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
    [Tenant("Session")]
    public class ConversationMembers:Entity<long>
    {
        /// <summary>
        /// 会话id
        /// </summary>
     
        public string ConversationId { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UserId { get; set; }


        /// <summary>
        ///  '角色：1-成员，2-管理员，3-群主',
        /// </summary>
        public int Role { get; set; }

        /// <summary>
        /// 在群里的昵称
        /// </summary>
        public string NickName { get; set; }


        /// <summary>
        /// 加入时间
        /// </summary>
        public DateTime JoinTime { get; set; }

        /// <summary>
        /// 禁言截止时间
        /// </summary>
        public DateTime MuteUntil { get; set; }

        /// <summary>
        /// 是否退出
        /// </summary>
        public bool IsDeleted { get; set; }


        /// <summary>
        /// 退出时间
        /// </summary>
        [SugarColumn(IsNullable =true)]
        public DateTime? DeletedAt { get; set; }
    }
}
