using DryIoc;
using IM.Application.Dto;
using IM.Application.IManager;
using IM.Application.Inputs;
using IM.Application.IServices;
using IM.Core.Config;
using IM.Core.Helper;
using IM.Model.Entity;
using IM.Shared.Enums;
using IM.Sqlsugar.Db;
using IMChat;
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

        readonly Repository<Conversations> _conversationsRepository;

        readonly Repository<ConversationMember> _conversationMemberRepository;

        readonly Repository<Messages> _messageRepository;

        readonly IUserManager _userManager;
        public LocalService(Repository<Users> userRepository, Repository<FriendRequest> friendRequestRepository,
            Repository<Conversations> conversationsRepository, Repository<ConversationMember> conversationMemberRepository, 
            IUserManager userManager, Repository<Messages> messageRepository)
        {
            _userRepository = userRepository;
            _friendRequestRepository = friendRequestRepository;
            _conversationsRepository = conversationsRepository;
            _conversationMemberRepository = conversationMemberRepository;
            _userManager= userManager;
            _messageRepository= messageRepository;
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
            userInfo.PhoneNumber = intput.PhoneNumber;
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

        public async Task<List<MessagePopupFriendDto>> GetMessagePopupFriendListAsync(long fromUserId)
        {
            var friendRequests = await _friendRequestRepository.GetListAsync(x => x.IsReadLocally == false && x.FromUserId != fromUserId);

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
        /// 好友申请是否存在
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        public async Task<bool> FriendRequestAnyAsync(string requestId)
        {
            return await _friendRequestRepository.IsAnyAsync(x => x.RequestId == requestId && x.Status == IMChat.FriendRequestStatus.Pending);
        }
        /// <summary>
        /// 已读好友请求
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        public async Task<bool> ReadFriendRequestAsync(string requestId)
        {
            var friendRequest = await _friendRequestRepository.GetFirstAsync(x => x.RequestId == requestId && x.IsReadLocally == false);
            if (friendRequest != null)
            {
                friendRequest.IsReadLocally = true;
                await _friendRequestRepository.UpdateAsync(friendRequest);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 回复好友申请
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<bool> ReplyFriendAsync(ReplyFriendAckInput input)
        {
            var friendRequest = await _friendRequestRepository.GetFirstAsync(x => x.RequestId == input.RequestId);
            if (friendRequest != null)
            {
                friendRequest.Status = input.Status;
                friendRequest.HandleTime = new DateTime(input.ServerTime);
                if (input.Status == IMChat.FriendRequestStatus.Rejected)
                {
                    friendRequest.RejectReason = input.ReplyMessage;
                }
                return await _friendRequestRepository.UpdateAsync(friendRequest);
            }
            return true;
        }
        /// <summary>
        /// 会话列表是否存在
        /// </summary>
        /// <param name="conversationId"></param>
        /// <returns></returns>
        public async Task<bool> ConversationIsAnyAsync(string conversationId)
        {
            return await _conversationsRepository.IsAnyAsync(x => x.ConversationId == conversationId);
        }


        /// <summary>
        /// 新增会话列表
        /// </summary>
        /// <returns></returns>
        public async Task<bool> AddConversationAsync(AddConversationInput input)
        {
            var conversations = new Conversations
            {
                ConversationId = input.ConversationId,
                Type = input.Type,
                CreatorId = input.CreateUserId
            };
            return await _conversationsRepository.InsertAsync(conversations);
        }


        /// <summary>
        /// 新增会话成员
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<bool> AddConversationMemberAsync(List<AddConversationMemberInput> input)
        {
            var listMembers = new List<ConversationMember>();
            foreach (var item in input)
            {
                listMembers.Add(new ConversationMember {
                    ConversationId = item.ConversationId,
                    UserId = item.UserId,
                    Alias = item.Alias,
                    ServerCustomAvatar=item.ServerCustomAvatar,
                    CustomAvatar = item.CustomAvatar
                });
            }
            return _conversationMemberRepository.InsertRangeAsync(listMembers);
        }

        public async Task<FriendRequestDto> GetFriendRequestAsync(string requestId)
        {
            var friendRequest = await _friendRequestRepository.GetFirstAsync(x => x.RequestId == requestId);

            if (friendRequest != null)
            {
                return new FriendRequestDto
                {
                    RequestId = friendRequest.RequestId,
                    FromUserId = friendRequest.FromUserId,
                    FromUserSnapshot = friendRequest.FromUserSnapshot,
                    ToUserId = friendRequest.ToUserId,
                    ToUserSnapshot = friendRequest.ToUserSnapshot,
                    Status = friendRequest.Status,
                    LocalStatus = friendRequest.LocalStatus,
                    Source = friendRequest.Source
                };
            }
            return null;
        }

        /// <summary>
        /// 新增用户
        /// </summary>
        /// <param name="intput"></param>
        /// <returns></returns>
        public async Task<bool> AddContactAsync(AddUserInfoInput input)
        {
            var user = new Users
            {
                UserAccount = input.UserAccount,
                UserId = input.UserId,
                Nickname = input.NickName,
                RealName = input.RealName,
                AvatarUrl = input.AvatarUrl,
                Gender = input.Gender,
                PhoneNumber = input.PhoneNumber,
                IsContact = true,
                Email = input.Email
            };
            await _userRepository.InsertAsync(user);
            return true;
        }

        /// <summary>
        /// 获取会话列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<ConversationListDto>> GetConversationsAsync(long notUserId)
        {
            var conversations=await _conversationsRepository.AsQueryable().Where(x=>x.IsDeleted==false).OrderByDescending(x => x.LastMessageTime).ToListAsync();
            var ids = conversations.Select(x => x.ConversationId).ToList();
            //获取成员
            var members =await _conversationMemberRepository.GetListAsync(x => ids.Contains(x.ConversationId) && x.Status == ConversationMemberStatus.Normal && x.UserId != notUserId);
            //获取每条会话对应的消息
            var messages = await _messageRepository.AsQueryable().OrderBy(x => x.SentTime).Where(x => ids.Contains(x.ConversationId)  && x.IsWithdrawn == false).Take(100).ToListAsync();

            var contacts = await _userRepository.GetListAsync(x => x.IsContact == true);
            List<ConversationListDto> results=new List<ConversationListDto>();
            foreach (var item in conversations)
            {
                var conversation = new ConversationListDto
                {
                    UserId = members.FirstOrDefault(x => x.ConversationId == item.ConversationId)?.UserId ?? 0,
                    Name = members.FirstOrDefault(x => x.ConversationId == item.ConversationId)?.Alias ?? "",
                    ServerCustomAvatar = members.FirstOrDefault(x => x.ConversationId == item.ConversationId)?.ServerCustomAvatar ?? "",
                    ConversationId = item.ConversationId,
                    AvatarLocalPath = members.FirstOrDefault(x => x.ConversationId == item.ConversationId)?.CustomAvatar ?? "",

                };
                var chatSession = new ChatSessionDto
                {
                    ConversationId = item.ConversationId,
                    ReceiverId = members.FirstOrDefault(x => x.ConversationId == item.ConversationId)?.UserId ?? 0
                };
                conversation.ChatSession = chatSession;
                var sessionMesages = messages.Where(x => x.ConversationId == item.ConversationId).OrderBy(x => x.SentTime).Select(x=> new TextMessageDto
                {
                    IsSelf = _userManager.UserInfo.UserId == x.SenderId,
                    SenderName = (_userManager.UserInfo.UserId == x.SenderId) ? _userManager.UserInfo.NickName : contacts.FirstOrDefault(f => f.UserId == x.SenderId)?.Nickname,
                    SendUserId = x.SenderId,
                    Type = MessageType.ChatMs,
                    Timestamp=x.SentTime,
                    Content = x.Metadata?.Text
                }).ToList();

                chatSession.Messages.AddRange(sessionMesages);
                results.Add(conversation);
            }
        
            return results;
        }

        /// <summary>
        /// 更新会话成员头像
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public async Task<bool> UpdateConversationMemberAvatarAsync(long userId, string url)
        {
            var member=await _conversationMemberRepository.GetFirstAsync(x => x.UserId == userId);
            if (member != null)
            {
                member.CustomAvatar = url;
                member.LastUpdatedTime = DateTime.Now;
               await _conversationMemberRepository.UpdateAsync(member);
            }
            return true;
        }

        /// <summary>
        /// 获取消息
        /// </summary>
        /// <param name="conversationId"></param>
        /// <returns></returns>

        public async Task<List<MessageBaseDto>> GetChatMessagesAsync(string conversationId)
        {
            var messages =await _messageRepository.AsQueryable().OrderBy(x=>x.SentTime).Where(x=>x.ConversationId==conversationId && x.IsWithdrawn==false).Take(100).ToListAsync();
            var result=new List<MessageBaseDto>();
            var contacts =await _userRepository.GetListAsync(x => x.IsContact == true);
            foreach (var message in messages) 
            {
                switch (message.Type)
                {
                    case ChatMessageType.Text:

                        result.Add(new TextMessageDto
                        {
                            IsSelf=_userManager.UserInfo.UserId==message.SenderId,
                            SenderName=(_userManager.UserInfo.UserId == message.SenderId)?_userManager.UserInfo.NickName: contacts.FirstOrDefault(x=>x.UserId==message.SenderId)?.Nickname,
                            SendUserId=message.SenderId,
                            Type=MessageType.ChatMs,
                            
                            Content=message.Metadata?.Text
                        });
                        break;
                }
            
            };
            return result;
        }

        /// <summary>
        /// 新增聊天信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<bool> AddChatMessagesAsync(AddChatMessagesInput input)
        {
            var message = new Messages
            {
                MessageId = input.MessageId,
                ConversationId = input.ConversationId,
                SenderId = input.SenderId,
                Type = input.Type,
                Content = input.Content,
                ContentShort = input.ContentShort,
                Metadata = input.Metadata,
                SentTime = input.SentTime

            };
          await  _messageRepository.InsertAsync(message);
            return true;
        }


    }
}
