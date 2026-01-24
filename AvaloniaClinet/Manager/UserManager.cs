using Avalonia.Collections;
using IM.Application;
using IM.Application.Dto;
using IM.Application.IManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Manager
{
    public class UserManager:IUserManager
    {
        public bool IsLogin { get; private set; } = false;

        public ContactState CurrentContactState { get; set; }

        public UserInfoDto UserInfo { get; set; }


        /// <summary>
        /// 单聊消息
        /// </summary>
        public AvaloniaList<FriendChatDto>? FriendChats { get; set; }
    }
}
