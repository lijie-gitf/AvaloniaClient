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
        public static ImPacket BuildLoginRequest(string userAccount,string password, string token="",
            string clientVersion = "1.0.0", string deviceInfo = "DotNetty Client")
        {
            var loginReq = new LoginRequest
            {
                UserAccount = userAccount,
                Password= password,
                Token = token,
                ClientVersion = clientVersion,
                DeviceInfo = deviceInfo
            };

            return BuildPacket(MessageType.Login, loginReq);
        }

        /// <summary>
        /// 构建登录响应包
        /// </summary>
        public static ImPacket BuildLoginResponse(uint requestSequence, bool success,
            string message = "", uint heartbeatInterval = 30)
        {
            var loginResp = new LoginResponse
            {
                Success = success,
                Message = message,
                SuggestedHeartbeatInterval = heartbeatInterval,
                SessionId = success ? Guid.NewGuid().ToString("N") : ""
            };

            return BuildPacket(MessageType.LoginR, loginResp, requestSequence, false);
        }

        /// <summary>
        /// 构建消息推送
        /// </summary>
        public static ImPacket BuildTextMessage(string sender, string receiver, string content)
        {
            var textMsg = new TextMessage
            {
                MessageId = Guid.NewGuid().ToString("N"),
                SenderId = sender,
                SenderName = "李四",
                ReceiverId = receiver,
                Content = content,
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };
            return BuildPacket(MessageType.ChatMs, textMsg);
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
        public static ImPacket BuildMessageAck(uint requestSequence, string messageId, bool success, string errorMessage = "")
        {
            var heartbeatAck = new MessageAck
            {
                MessageId = messageId,
                Success = success,
                ErrorMessage = errorMessage,
                ServerTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };

            return BuildPacket(MessageType.MsAck, heartbeatAck, requestSequence, false);
        }
        private static uint GetNextSequence()
        {
            return (uint)System.Threading.Interlocked.Increment(ref _globalSequence);
        }
    }
}
