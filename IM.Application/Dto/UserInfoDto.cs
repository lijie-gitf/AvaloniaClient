using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Dto
{

    /// <summary>
    /// 用户信息dto
    /// </summary>
    public record UserInfoDto
    {
        /// <summary>
        /// 用户id
        /// </summary>
        public long UserId { get; set; }


        /// <summary>
        /// 昵称 (可修改)
        /// </summary>

        public string? NickName { get; set; }

        /// <summary>
        /// 真实姓名 (可选，用于实名)
        /// </summary>

        public string? RealName { get; set; }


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


        public string Avatar { get; set; } = "avares://AvaloniaClinet/Assets/images/tx1.png";


    }
}
