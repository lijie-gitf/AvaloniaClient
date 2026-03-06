using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Model
{
    /// <summary>
    /// 用户信息
    /// </summary>
    public class UserInfo
    {

        private static UserInfo instance;

        /// <summary>
        /// 当前用户信息
        /// </summary>
        public static UserInfo CurrentUser
        {
            get { return instance; }

            private set { instance = value; }
        }

        public static void SetUserInfo(UserInfo user)
        {
            instance = user;
        }
        /// <summary>
        /// 用户id
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }

        public string NickName { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string Phone { get; set; }


        /// <summary>
        /// 头像url
        /// </summary>
        public string AvatarLocalPath { get; set; }
    }
}
