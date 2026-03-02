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
    /// 用户资料同步记录表
    /// </summary>
    [Tenant("Session")]
    public class UserSyncRecord:Entity<long>
    {

        /// <summary>
        /// 同步模块，user
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 最新同步时间
        /// </summary>
        public long LastSysnTime { get; set; }


        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
