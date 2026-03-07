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
        Task<List<MessagePopupFriendDto>> GetMessagePopupFriendListAsync();


        /// <summary>
        /// 已读好友申请
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        Task<bool> ReadFriendRequestAsync(string requestId);
    }
}
