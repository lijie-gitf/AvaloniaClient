using Avalonia.Collections;
using AvaloniaClinet.ViewModels;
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
        /// 添加会话
        /// </summary>
        public Action<ConversationListDto> AddConversation { get; set; }

        /// <summary>
        /// 薪资聊天消息
        /// </summary>
        public Action<MessageBaseDto> AddChatMessage { get; set; }
    }
}
