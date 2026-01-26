using Avalonia.Collections;
using IM.Application.Dto;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.IManager
{
    public interface IUserManager
    {
        // 是否登录
        bool IsLogin { get; }

        ContactState CurrentContactState { get; set; }

        /// <summary>
        /// 登录用户信息
        /// </summary>
        UserInfoDto UserInfo { get; set; }

        /// <summary>
        /// 添加会话
        /// </summary>
        Action<ConversationListDto> AddConversation { get; set; }

        /// <summary>
        /// 薪资聊天消息
        /// </summary>
        Action<MessageBaseDto> AddChatMessage { get; set; }

    }
}
