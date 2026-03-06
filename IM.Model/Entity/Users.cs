using IM.Shared.Enums;
using IM.Sqlsugar.Abstract;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace IM.Model.Entity
{

    /// <summary>
    /// 用户表
    /// </summary>
    [Tenant("Session")]
    public class Users : Entity<long>
    {


        /// <summary>
        /// 用户id
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserAccount { get; set; }


        /// <summary>
        /// 昵称
        /// </summary>
        public string Nickname { get; set; }

        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }


        /// <summary>
        /// 头像路径
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string? AvatarUrl { get; set; }


        /// <summary>
        /// 本地头像路径
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string? AvatarLocalPath { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        public Gender Gender { get; set; }



        /// <summary>
        /// 手机号
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string PhoneNumber { get; set; }


        /// <summary>
        /// 邮箱
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string Email { get; set; }


        /// <summary>
        /// 是否联系人
        /// </summary>
        public bool IsContact { get; set; }


        /// <summary>
        /// 是否标星
        /// </summary>
        public bool IsStarred { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string? Remark { get; set; }

        /// <summary>
        /// 拼音
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string? Pinyin { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? LastUpdateTime { get; set; }


    }
}
