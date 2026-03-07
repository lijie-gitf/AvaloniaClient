using IM.Application.Dto;
using IM.Application.Inputs;
using IM.Application.IServices;
using IM.Core.Config;
using IM.Core.Helper;
using IM.Model.Entity;
using IM.Shared.Enums;
using IM.Sqlsugar.Db;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Services
{
    public class LocalService : ILocalService
    {
        readonly Repository<Users> _userRepository;
        readonly Repository<FriendRequest> _friendRequestRepository;
        public LocalService(Repository<Users> userRepository, Repository<FriendRequest> friendRequestRepository)
        {
            _userRepository = userRepository;
            _friendRequestRepository = friendRequestRepository;
        }
        public UserInfoDto GetUserById(long userId)
        {
            var userInfo = _userRepository.GetFirst(x => x.UserId == userId);
            if (userInfo == null)
            {
                return null;
            }
            return new UserInfoDto
            {
                UserId = userInfo.UserId,
                NickName = userInfo.Nickname,
                RealName = userInfo.RealName,
                AvatarLocalPath = userInfo.AvatarLocalPath,
                AvatarUrl = userInfo.AvatarUrl,
                Email = userInfo.Email,
                PhoneNumber = userInfo.PhoneNumber,
                UserAccount = userInfo.UserAccount,
                Gender = userInfo.Gender
            };
        }

        public async Task<bool> UpdateAvatarAsync(long userId, string localAvatarPath, string serverAvatarPath)
        {
            var userInfo = await _userRepository.GetFirstAsync(x => x.UserId == userId);
            userInfo.AvatarLocalPath = localAvatarPath;
            userInfo.AvatarUrl = serverAvatarPath;
            userInfo.LastUpdateTime = DateTime.Now;
            await _userRepository.UpdateAsync(userInfo);
            return true;
        }
        public async Task<bool> UpdateUserInfoAsync(long userId, UserInfoIntput intput)
        {
            var userInfo = await _userRepository.GetFirstAsync(x => x.UserId == userId);
            userInfo.RealName = intput.RealName;
            userInfo.Nickname = intput.NickName;
            userInfo.Email = intput.Email;
            userInfo.Gender = intput.Gender;
            userInfo.PhoneNumber = intput.Phone;
            userInfo.LastUpdateTime = DateTime.Now;
            await _userRepository.UpdateAsync(userInfo);
            return true;
        }


        /// <summary>
        /// 获取好友申请快照
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        public async Task<FriendRequestSnapshotDto> GetFriendRequestSnapshotAsync(string requestId)
        {
            var friendRequest = await _friendRequestRepository.GetFirstAsync(x => x.RequestId == requestId);
            if (friendRequest != null)
            {
                return new FriendRequestSnapshotDto
                {
                    UserId = friendRequest.FromUserId,
                    NickName = friendRequest.FromUserSnapshot?.NickName,
                    AvatarUrl = $"{AppSettings.IM_ServerClient.BaseAddress}Files/Query/{friendRequest.FromUserSnapshot?.AvatarUrl}",
                    Note = friendRequest.Note,
                    GenderName = friendRequest.FromUserSnapshot?.Gender == Gender.Male ? "男" : "女"
                };
            }
            return null;
        }
        /// <summary>
        /// 获取需要托盘显示的好友信息
        /// </summary>
        /// <returns></returns>

        public async Task<List<MessagePopupFriendDto>> GetMessagePopupFriendListAsync()
        {
            var friendRequests = await _friendRequestRepository.GetListAsync(x => x.IsReadLocally == false);

            if (friendRequests != null)
            {
                var dtos = friendRequests.OrderByDescending(x => x.RequestTime).Select(x => new MessagePopupFriendDto
                {
                    Title = "好友申请",
                    Note = x.Note,
                    MessageType = IMChat.MessageType.Friend,
                    Time = x.RequestTime,
                    RequestId = x.RequestId,
                    FromUserId = x.FromUserId,

                }).ToList();
                return dtos;
            }
            return null;
        }

        /// <summary>
        /// 已读好友请求
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        public async Task<bool> ReadFriendRequestAsync(string requestId)
        {
            var friendRequest = await _friendRequestRepository.GetFirstAsync(x => x.RequestId == requestId);
            if (friendRequest != null)
            {
                friendRequest.IsReadLocally = true;
                await _friendRequestRepository.UpdateAsync(friendRequest);
            }
            return true;
        }
    }
}
