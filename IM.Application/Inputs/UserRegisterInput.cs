using IM.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Inputs
{
    /// <summary>
    /// 注册用户参数
    /// </summary>
    public class UserRegisterInput
    {
     

        /// <summary>
        /// 全局唯一用户名 (用于登录和展示，唯一索引)
        /// </summary>

    
        public string UserAccount { get; set; }
       


        /// <summary>
        /// 密码
        /// </summary>

        public string Password { get; set; }
     

        /// <summary>
        /// 昵称 (可修改)
        /// </summary>
   
        public string NickName { get; set; }

        /// <summary>
        /// 真实姓名 (可选，用于实名)
        /// </summary>

    
        public string RealName { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
      
        public Gender Gender { get; set; }



        /// <summary>
        /// 手机号 (唯一索引，用于登录和找回)
        /// </summary>

        public string PhoneNumber { get; set; }

        /// <summary>
        /// 邮箱 (唯一索引，用于登录和通知)
        /// </summary>


        public string? Email { get; set; }

    }
}
