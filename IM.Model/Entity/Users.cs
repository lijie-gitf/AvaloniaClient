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
    public enum Gender
    {
        Unknown = 0,
        Male = 1,
        Female = 2
    }
    /// <summary>
    /// 用户表
    /// </summary>
    public class Users : Entity<long>
    {
        /// <summary>
        /// 服务端用户id
        /// </summary>
        public long ServerUserId { get; set; }


        /// <summary>
        /// 用户唯一标识
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string Username { get; set; }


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
        public string AvatarUrl { get; set; }


        /// <summary>
        /// 本地头像路径
        /// </summary>
        public string AvatarLocalPath { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        public Gender Gender { get; set; }



        /// <summary>
        /// 手机号
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string Mobile { get; set; }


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
        public string Remark { get; set; }

        /// <summary>
        /// 拼音
        /// </summary>
        public string Pinyin { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? LastUpdateTime { get; set; }

        /// <summary>
        /// 同步版本
        /// </summary>
        public int SyncVersion { get; set; }

    }
}
