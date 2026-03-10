using IM.Application.Dto;
using IM.Application.Inputs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.IServices
{
    public interface ILocalService
    {
        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
       UserInfoDto GetUserById(long userId);

        /// <summary>
        /// 更新头像
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="avatarPath"></param>
        /// <returns></returns>
        Task<bool> UpdateAvatarAsync(long userId, string localAvatarPath, string serverAvatarPath);



        /// <summary>
        /// 编辑用户信息
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<bool> UpdateUserInfoAsync(long userId, UserInfoIntput intput);


        /// <summary>
        /// 获取好友申请快照
        /// </summary>
        /// <returns></returns>
        Task<FriendRequestSnapshotDto> GetFriendRequestSnapshotAsync(string requestId);

        /// <summary>
        /// 获取需要托盘显示的好友信息
        /// </summary>
        /// <returns></returns>
        Task<List<MessagePopupFriendDto>> GetMessagePopupFriendListAsync(long fromUserId);

        /// <summary>
        /// 好友申请是否存在
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        Task<bool> FriendRequestAnyAsync(string requestId);

        /// <summary>
        /// 回复好友申请
        /// </summary>
        /// <returns></returns>
        Task<bool> ReplyFriendAsync(ReplyFriendAckInput input);

        /// <summary>
        /// 已读好友申请
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        Task<bool> ReadFriendRequestAsync(string requestId);

        /// <summary>
        /// 会话列表是否存在
        /// </summary>
        /// <param name="conversationId"></param>
        /// <returns></returns>
        Task<bool> ConversationIsAnyAsync(string conversationId);


        /// <summary>
        /// 新增会话列表
        /// </summary>
        /// <returns></returns>
        Task<bool> AddConversationAsync(AddConversationInput input);


        /// <summary>
        /// 新增会话成员
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<bool> AddConversationMemberAsync(List<AddConversationMemberInput> input);

        /// <summary>
        /// 获取好友申请
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        Task<FriendRequestDto> GetFriendRequestAsync(string requestId);

        /// <summary>
        /// 添加联系人
        /// </summary>
        /// <param name="intput"></param>
        /// <returns></returns>
        Task<bool> AddContactAsync(AddUserInfoInput input);

        /// <summary>
        /// 获取会话列表,notUserId排除的会话成员，这里只自己
        /// </summary>
        /// <returns></returns>
        Task<List<ConversationListDto>> GetConversationsAsync(long notUserId);

        /// <summary>
        /// 更新会话成员头像
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        Task<bool> UpdateConversationMemberAvatarAsync(long userId,string url);


        /// <summary>
        /// 获取聊天消息
        /// </summary>
        /// <returns></returns>
        Task<List<MessageBaseDto>> GetChatMessagesAsync(string conversationId);

        /// <summary>
        /// 新增聊天消息
        /// </summary>
        /// <returns></returns>
        Task<bool> AddChatMessagesAsync(AddChatMessagesInput input);
    }
}
