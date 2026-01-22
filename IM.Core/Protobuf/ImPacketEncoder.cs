using DotNetty.Buffers;
using DotNetty.Codecs;
using DotNetty.Transport.Channels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Protobuf
{
    public class ImPacketEncoder : MessageToMessageEncoder<ImPacket>
    {
        protected override void Encode(IChannelHandlerContext context, ImPacket packet, List<object> output)
        {
            if (packet == null)
                return;

            try
            {
                // 1. 计算总长度：固定头(11字节) + 消息体长度
                int bodyLength = packet.BodyBytes?.Length ?? 0;
                int totalLength = ImProtocolConstants.FIXED_HEADER_LENGTH + bodyLength;

                // 2. 长度检查
                if (totalLength > ImProtocolConstants.MAX_PACKET_SIZE)
                {
                    throw new InvalidOperationException(
                        $"数据包过大: {totalLength}字节，最大支持{ImProtocolConstants.MAX_PACKET_SIZE}字节");
                }

                packet.Length = totalLength; // 更新packet中的长度字段

                // 3. 分配ByteBuffer
                IByteBuffer buffer = context.Allocator.Buffer(totalLength);

                // 4. 写入长度字段（4字节）
                buffer.WriteInt(totalLength);

                // 5. 写入消息类型（2字节）
                buffer.WriteShort((ushort)packet.MessageType);

                // 6. 写入状态（1字节）
                buffer.WriteByte(packet.Status);

                // 7. 写入序列号（4字节）
                // 注意：WriteInt接受int参数，但我们需要写入uint
                // uint转int可能溢出，但序列号通常不会超过int.MaxValue
                if (packet.Sequence > int.MaxValue)
                {
                    throw new InvalidOperationException($"序列号过大: {packet.Sequence}");
                }
                buffer.WriteInt((int)packet.Sequence);

                // 8. 写入消息体（如果有）
                if (bodyLength > 0)
                {
                    buffer.WriteBytes(packet.BodyBytes);
                }

                output.Add(buffer);
            }
            catch (Exception ex)
            {
                context.FireExceptionCaught(new EncoderException($"编码ImPacket失败: {ex.Message}", ex));
            }
        }
    }
}
