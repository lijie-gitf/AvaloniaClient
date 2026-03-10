using Avalonia.Threading;
using Dm.util;
using DotNetty.Common.Utilities;
using DryIoc.ImTools;
using Google.Protobuf.WellKnownTypes;
using IM.Application.Data;
using IM.Application.Dto;
using IM.Application.IManager;
using IM.Application.IServices;
using IM.Application.Publishers;
using IM.Core.Events;
using IM.Core.Helper;
using IM.Model.Entity;
using IM.Model.Model;
using IM.Sqlsugar.Db;
using IMChat;
using Newtonsoft.Json;
using Prism.Ioc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.MessageHandler
{
    public class ChatMessageHandler : MessageHandlerBase
    {

        private readonly IUserManager _userDtoManager;

        private readonly SemaphoreSlim _semaphoreSlim = new(1, 1);
        private readonly SemaphoreSlim _semaphoreSlim2 = new(1, 1);
        private readonly IChatMessagePublisher _publisher;

        public ChatMessageHandler(IContainerProvider containerProvider, IUserManager userDtoManager, IChatMessagePublisher publisher) :
            base(containerProvider)
        {

            _userDtoManager = userDtoManager;
            _publisher = publisher;

        }

        protected override void OnRegisterEvent(IEventAggregator eventAggregator)
        {
            //订阅好友消息事件
            var token1 = eventAggregator.GetEvent<ResponseEvent<ChatMessage>>()
                .Subscribe(d => ExecuteInScope(d, TextChatMessage));
            _subscriptionTokens.Add(token1);//将订阅加入集合

            var token2 = eventAggregator.GetEvent<ResponseEvent<HeartbeatAck>>()
                .Subscribe(d => ExecuteInScope(d, OnHeartbeatAck));//心跳检查

            //订阅好友申请事件
            var token3 = eventAggregator.GetEvent<ResponseEvent<FriendRequests>>()
                .Subscribe(d => ExecuteInScope(d, ApplyFriendRequests));//好友申请

            //订阅好友已读事件

            var token4 = eventAggregator.GetEvent<ResponseEvent<FriendRequestRead>>()
           .Subscribe(d => ExecuteInScope(d, FriendRequestReadAsync));//好友申请已读

            //订阅好友申请回复事件
            var token5 = eventAggregator.GetEvent<ResponseEvent<ReplyFriendRequests>>()
        .Subscribe(d => ExecuteInScope(d, ReplyFriendRequestsAsync));//好友申请

        }

        /// <summary>
        /// 处理服务器主动推送的好友消息，后续逻辑按自己想法来
        /// </summary>
        /// <param name="scopedprovider"></param>
        /// <param name="message"></param>
        private async Task TextChatMessage(IScopedProvider scopedprovider, ChatMessage chatMessage)
        {
            await _semaphoreSlim2.WaitAsync();


            //步骤1、写入数据库
            using (var scop = _containerProvider.CreateScope())
            {
               
                var localSrevice = scop.Resolve<ILocalService>();
                var message = new Inputs.AddChatMessagesInput
                {
                    MessageId=chatMessage.MessageId.toString(),
                    ConversationId=chatMessage.ConversationId,
                    SenderId=chatMessage.SenderId,
                    Type=chatMessage.ChatType,
                    Content= chatMessage.Content,
                    ContentShort=chatMessage.ContentPreview,
                    Metadata=chatMessage.Metadata,
                    SentTime=chatMessage.Timestamp

                };
               await localSrevice.AddChatMessagesAsync(message);
            }
                // 步骤2、生效消息Dto
                if (chatMessage.ChatType == ChatMessageType.Text)
            {
                var json = JsonConvert.SerializeObject(chatMessage);
                var textDto = new TextMessageDto
                {

                    SenderName = chatMessage.SenderName,
                    Timestamp = chatMessage.Timestamp,
                    SendUserId = chatMessage.SenderId,
                    Type = MessageType.ChatMs,
                    ConversationId = chatMessage.ConversationId,
                    Content = chatMessage.Metadata.Text
                };
                //步骤3、处理图片，语音，文件等资源



                //步骤5，将生成的消息DTO加入到聊天列表，在UI线程处理，更新IU界面
                await _publisher.PushChatMessageAsync(textDto);//发布消息

                await _publisher.PushTrayIconAsync(new TrayIconMessageDto
                {
                    Title = "消息通知",
                    ConversationId = chatMessage.ConversationId,
                    Time = DatetimeHelper.ConvertTimestampDateTime(chatMessage.Timestamp),
                    MessageType = MessageType.ChatMs,
                    Message = textDto.Content.ToString()
                });//发布托盘消息

                await _publisher.PushToolTaskMessageAsync();//触发工具栏消息提醒
            }



            _semaphoreSlim2.Release();
        }

        /// <summary>
        /// 心跳检查
        /// </summary>
        /// <param name="scopedProvider"></param>
        /// <param name="heartbeatAck"></param>
        /// <returns></returns>
        private Task OnHeartbeatAck(IScopedProvider scopedProvider, HeartbeatAck heartbeatAck)
        {
            Console.WriteLine($"心跳检查{heartbeatAck.ServerTime}");
            return Task.CompletedTask;
        }

        private async Task ApplyFriendRequests(IScopedProvider scopedProvider, FriendRequests friendRequests)
        {
            using (var scop = _containerProvider.CreateScope())
            {
                var _FriendRequestRepository = scop.Resolve<Repository<FriendRequest>>();
                await _FriendRequestRepository.InsertAsync(new FriendRequest
                {
                    RequestId = friendRequests.RequestId,
                    FromUserId = friendRequests.FromUserId,
                    ToUserId = friendRequests.ToUserId,
                    Note = friendRequests.Note,
                    Source = friendRequests.Source,
                    Status = friendRequests.Status,
                    FromUserSnapshot = friendRequests.FromUserSnapshot == null ? null : JsonConvert.DeserializeObject<UserSnapshot>(friendRequests.FromUserSnapshot),
                    ToUserSnapshot = friendRequests.FromUserSnapshot == null ? null : JsonConvert.DeserializeObject<UserSnapshot>(friendRequests.ToUserSnapshot),
                    RequestTime = DatetimeHelper.ConvertTimestampDateTime(friendRequests.Timestamp)
                });
            }
            if (_userManager.UserInfo.UserId != friendRequests.FromUserId)
            {
                await _publisher.PushTrayIconAsync(new TrayIconMessageDto
                {
                    Title = "好友申请",
                    Time = DatetimeHelper.ConvertTimestampDateTime(friendRequests.Timestamp),
                    MessageType = MessageType.Friend,
                    RequestId = friendRequests.RequestId,
                    FromUserId = friendRequests.FromUserId,
                    Message = friendRequests.Note
                });//发布托盘消息
            }
     
        

        }
        /// <summary>
        /// 对方已读
        /// </summary>
        /// <returns></returns>
        private async Task FriendRequestReadAsync(IScopedProvider scopedProvider,FriendRequestRead friendRequestRead)
        {
            using (var scop = _containerProvider.CreateScope())
            {
                var friendRequestRepository = scop.Resolve<Repository<FriendRequest>>();
                var friendRequest = await friendRequestRepository.GetFirstAsync(x => x.RequestId == friendRequestRead.RequestId);
                if (friendRequest != null)
                { 
                    friendRequest.IsReadLocally= true;
                    friendRequest.HandleTime = new DateTime(friendRequestRead.Timestamp);
                    await friendRequestRepository.UpdateAsync(friendRequest);
                }


            }

        }

        private async Task ReplyFriendRequestsAsync(IScopedProvider scopedProvider, ReplyFriendRequests replyFriendRequests)
        {
            await _publisher.PushReplyFriendAsync(new ReplyFriendDto { 
             ReplyMessage = replyFriendRequests.ReplyMessage,
             RequestId=replyFriendRequests.RequestId,
             Source=replyFriendRequests.Source,
             Status=replyFriendRequests.Status,
             Notice=replyFriendRequests.Notice,
             ServerTime=replyFriendRequests.ServerTime,
            });
      
        }

        // 辅助方法：判断是否应该显示时间（时间间隔超过5分钟）
        bool ShouldShowTime(DateTime current, DateTime previous)
        {
            return current - previous > TimeSpan.FromMinutes(3);
        }
    }
}
