using Google.Protobuf;
using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Protobuf
{
    public static class ImProtocolConstants
    {
        // 协议固定头部长度（不包含长度字段自身）
        public const int FIXED_HEADER_LENGTH = 11; // 类型(2) + 状态(1) + 序列号(4) + 长度(4)

        // 各个字段的偏移量（从0开始）
        public const int LENGTH_FIELD_OFFSET = 0;      // 长度字段偏移量
        public const int LENGTH_FIELD_LENGTH = 4;      // 长度字段自身长度
        public const int TYPE_FIELD_OFFSET = 4;        // 类型字段偏移量
        public const int STATUS_FIELD_OFFSET = 6;      // 状态字段偏移量
        public const int SEQUENCE_FIELD_OFFSET = 7;    // 序列号字段偏移量
        public const int BODY_FIELD_OFFSET = 11;       // 消息体偏移量

        // 协议限制
        public const int MAX_PACKET_SIZE = 65535;      // 最大包大小64KB

        // 状态位定义
        public const byte STATUS_REQUEST = 0x00;       // 请求
        public const byte STATUS_RESPONSE = 0x01;      // 响应
        public const byte STATUS_COMPRESSED = 0x80;    // 压缩标志

        // 消息类型到Protobuf解析器的映射
        public static readonly Dictionary<MessageType, MessageParser> MessageParsers = new()
    {
        { MessageType.Heartb, Heartbeat.Parser },
        { MessageType.HeartbAck, HeartbeatAck.Parser },
        { MessageType.Login, LoginRequest.Parser },
        { MessageType.LoginR, LoginResponse.Parser },
        { MessageType.ChatMs, ChatMessage.Parser }

    };
    }
}
