using IM.Shared.Enums;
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
    public class UserInfoDto: BindableBase
    {
        /// <summary>
        /// 用户id
        /// </summary>
        private long _userId;
        public long UserId
        {
            get => _userId;
            set => SetProperty(ref _userId, value);
        }


        /// <summary>
        /// 昵称 (可修改)
        /// </summary>

        private string? _nickName;
        public string? NickName
        {
            get => _nickName;
            set => SetProperty(ref _nickName, value);
        }

        /// <summary>
        /// 真实姓名 (可选，用于实名)
        /// </summary>

        public string? RealName { get; set; }

        public Gender Gender { get; set; }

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
        public string PhoneNumber { get; set; }

        private string? _avatarUrl;
        public string? AvatarUrl
        {
                get => _avatarUrl;
                set => SetProperty(ref _avatarUrl, value);
            
        }

        public string UserAccount { get; set; }

        private string _avatarLocalPath;
        public string AvatarLocalPath
        {
            get => _avatarLocalPath;
            set => SetProperty(ref _avatarLocalPath, value);
        }
      

    }
}
