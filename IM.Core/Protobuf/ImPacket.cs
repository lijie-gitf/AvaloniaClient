using Google.Protobuf;
using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Protobuf
{
    // 协议包对象，用于在DotNetty的Pipeline中传递
    public class ImPacket
    {
        // 协议头字段
        public int Length { get; set; }           // 整个数据包长度（包括长度头自身）
        public MessageType MessageType { get; set; } // 消息类型
        public byte Status { get; set; }          // 状态/标志位
        public uint Sequence { get; set; }        // 序列号

        // 消息体（Protobuf序列化后的字节）
        public byte[] BodyBytes { get; set; }

        // 辅助属性
        public bool IsRequest => (Status & ImProtocolConstants.STATUS_RESPONSE) == 0;
        public bool IsResponse => (Status & ImProtocolConstants.STATUS_RESPONSE) != 0;
        public bool IsCompressed => (Status & ImProtocolConstants.STATUS_COMPRESSED) != 0;

        // 从BodyBytes中解析出具体的Protobuf消息
        public T GetBody<T>() where T : IMessage<T>, new()
        {
            if (BodyBytes == null || BodyBytes.Length == 0)
                return default;

            var parser = new MessageParser<T>(() => new T());
            return parser.ParseFrom(BodyBytes);
        }

        // 设置BodyBytes（从Protobuf消息）
        public void SetBody<T>(T message) where T : IMessage
        {
            BodyBytes = message?.ToByteArray() ?? Array.Empty<byte>();
        }
    }
}
