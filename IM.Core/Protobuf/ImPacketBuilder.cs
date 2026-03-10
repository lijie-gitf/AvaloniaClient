using Google.Protobuf;
using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Protobuf
{
    public static class ImPacketBuilder
    {
        private static uint _globalSequence = 1;

        /// <summary>
        /// 构建基础数据包
        /// </summary>
        public static ImPacket BuildPacket(MessageType messageType, IMessage body = null,
            uint sequence = 0, bool isRequest = true, bool isCompressed = false)
        {
            // 生成序列号
            if (sequence == 0)
            {
                sequence = GetNextSequence();
            }

            // 构建状态字节
            byte status = 0;
            if (!isRequest) status |= ImProtocolConstants.STATUS_RESPONSE;
            if (isCompressed) status |= ImProtocolConstants.STATUS_COMPRESSED;

            // 构建数据包
            var packet = new ImPacket
            {
                MessageType = messageType,
                Status = status,
                Sequence = sequence
            };

            // 设置消息体
            if (body != null)
            {
                packet.SetBody(body);
            }

            return packet;
        }

        /// <summary>
        /// 构建登录请求包
        /// </summary>
        public static ImPacket BuildLoginRequest(string userAccount, string password, string token = "",
            string clientVersion = "1.0.0", string deviceInfo = "DotNetty Client")
        {
            var loginReq = new LoginRequest
            {
                UserAccount = userAccount,
                Password = password,
                Token = token,
                ClientVersion = clientVersion,
                DeviceInfo = deviceInfo
            };

            return BuildPacket(MessageType.Login, loginReq);
        }


        /// <summary>
        /// 构建消息
        /// </summary>
        /// <param name="sender">发送人用户id</param>
        /// <param name="receiver">接收人用户id</param>
        /// <param name="conversationId">会话id</param>
        /// <param name="chatMessageType">会话类型</param>
        /// <param name="metadata">元组信息</param>
        /// <param name="mentionedUserIds">@的用户id</param>
        /// <param name="parent_MessageId">引用的消息id</param>
        /// <returns></returns>
        public static ImPacket BuildChatMessage(long sender, long receiverId, string senderName, string conversationId, long messageId,
       ChatMessageType chatMessageType, MessageMetadata metadata, string content, long timestamp, List<long> mentionedUserIds = null, string parentMessageId = "")
        {

            var chatMsg = new ChatMessage
            {
                ChatType = chatMessageType,
                SenderId = sender,
                MessageId = messageId,
                ReceiverId = receiverId,
                SenderName = senderName,
                ConversationId = conversationId,
                Metadata = metadata,
                Sequence = GetNextSequence(),
                Content = content,
                Timestamp = timestamp,
                ParentMessageId = parentMessageId
            };

            if (mentionedUserIds != null)
            {
                chatMsg.MentionedUserIds.Add(mentionedUserIds);
            }
            return BuildPacket(MessageType.ChatMs, chatMsg);
        }
        /// <su
        /// <summary>
        /// 构建登录响应包
        /// </summary>
        public static ImPacket BuildLoginResponse(uint requestSequence, bool success,
            string userId = "",
            string message = "", uint heartbeatInterval = 30)
        {
            var loginResp = new LoginResponse
            {
                Success = success,
                Message = message,
                UserId = userId,
                SuggestedHeartbeatInterval = heartbeatInterval,
                SessionId = success ? Guid.NewGuid().ToString("N") : ""
            };

            return BuildPacket(MessageType.LoginR, loginResp, requestSequence, false);
        }


        /// <summary>
        /// 构建心跳包
        /// </summary>
        public static ImPacket BuildHeartbeat()
        {
            var heartbeat = new Heartbeat
            {
                ClientTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };

            return BuildPacket(MessageType.Heartb, heartbeat);
        }

        /// <summary>
        /// 构建心跳响应包
        /// </summary>
        public static ImPacket BuildHeartbeatAck(uint requestSequence)
        {
            var heartbeatAck = new HeartbeatAck
            {
                ServerTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };

            return BuildPacket(MessageType.HeartbAck, heartbeatAck, requestSequence, false);
        }

        /// <summary>
        /// 构建消息响应包
        /// </summary>
        /// <param name="requestSequence"></param>
        /// <returns></returns>
        public static ImPacket BuildMessageAck(uint requestSequence,long messageId, bool success,string errorMessage="")
        {
            var heartbeatAck = new MessageAck
            {
                MessageId=messageId,
                Success=success,
                ErrorMessage=errorMessage,
                ServerTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };

            return BuildPacket(MessageType.MsAck, heartbeatAck, requestSequence, false);
        }

        /// <summary>
        /// 构建好友申请包
        /// </summary>
        /// <param name="requestSequence"></param>
        /// <param name="requestId">唯一业务id</param>
        /// <param name="from_UserId">发起人</param>
        /// <param name="to_UserId">好友id</param>
        /// <param name="note">申请内容</param>
        /// <returns></returns>
        public static ImPacket BuildFriendRequest(string requestId, long fromUserId, long toUserId, string note, FriendRequestSource source, string fromUserSnapshot = null, string toUserSnapshot=null)
        {
            var friendRequest = new IMChat.FriendRequests
            {
                RequestId = requestId,
                FromUserId = fromUserId,
                ToUserId = toUserId,
                Note = note,
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                Status = FriendRequestStatus.Pending,
                Source = source,
                FromUserSnapshot = fromUserSnapshot,
                ToUserSnapshot = toUserSnapshot
            };
            return BuildPacket(MessageType.Friend, friendRequest);
        }
        /// <summary>
        /// 构建好于申请回复
        /// </summary>
        /// <param name="requestSequence"></param>
        /// <param name="requestId"></param>
        /// <param name="source"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static ImPacket BuildReplyFriendRequests(string requestId, FriendRequestSource source, FriendRequestStatus status, long serverTime, string notice = null, string replyMessage = null)
        {
            var replyFriendRequests = new ReplyFriendRequests
            {
                RequestId = requestId,
                Source = source,
                Status = status,
                Notice = notice,
                ReplyMessage = replyMessage,
                ServerTime = serverTime
            };
            return BuildPacket(MessageType.ReplyFriend, replyFriendRequests);
        }

        /// <summary>
        /// 构建好友申请回执
        /// </summary>
        /// <param name="requestSequence"></param>
        /// <param name="requestId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static ImPacket BuildFriendRequestAck(uint requestSequence, string requestId, int status)
        {
            var friendRequestAck = new FriendRequestAck
            {
                RequestId = requestId,
                ServerTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                Status = status
            };
            return BuildPacket(MessageType.FriendAck, friendRequestAck, requestSequence, false);
        }

        /// <summary>
        /// 好友已读
        /// </summary>
        /// <param name="requestId"></param>
        /// <param name="Timestamp"></param>
        /// <returns></returns>
        public static ImPacket BuildFriendRequestRead(string requestId, long Timestamp)
        {
            var replyFriendRequests = new FriendRequestRead
            {
                RequestId = requestId,
                Timestamp = Timestamp
            };
            return BuildPacket(MessageType.FriendRead, replyFriendRequests);
        }
        private static uint GetNextSequence()
        {
            return (uint)System.Threading.Interlocked.Increment(ref _globalSequence);
        }
    }
}
