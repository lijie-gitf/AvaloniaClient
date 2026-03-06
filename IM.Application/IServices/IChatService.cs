using IM.Application.Dto;
using IM.Application.Inputs;
using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.IServices
{
    /// <summary>
    /// 聊天处理
    /// </summary>
    public interface IChatService
    {
        Task<MessageAckDto> SendMessageAsync(ChatMessageInput input,long receiverId, string conversationId);

        Task<ApplyFriendAckDto> ApplyFriendAsync(ApplyFriendInput input);
    }
}
