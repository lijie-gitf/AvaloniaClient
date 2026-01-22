using DotNetty.Buffers;
using DotNetty.Codecs;
using DotNetty.Transport.Channels;
using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Protobuf
{
    public class ImPacketDecoder : ByteToMessageDecoder
    {
        /// <summary>
        /// 解码器
        /// </summary>
        protected override void Decode(IChannelHandlerContext context, IByteBuffer input, List<object> output)
        {
            // 1. 可读字节小于头部长度，等待更多数据
            if (input.ReadableBytes < ImProtocolConstants.FIXED_HEADER_LENGTH)
            {
                return;
            }

            // 2. 标记当前读取位置
            input.MarkReaderIndex();

            // 3. 读取长度字段（4字节）
            int packetLength = input.ReadInt();

            // 4. 长度合法性检查
            if (packetLength < ImProtocolConstants.FIXED_HEADER_LENGTH ||
                packetLength > ImProtocolConstants.MAX_PACKET_SIZE)
            {
                context.FireExceptionCaught(new DecoderException(
                    $"非法数据包长度: {packetLength}，应在{ImProtocolConstants.FIXED_HEADER_LENGTH}到{ImProtocolConstants.MAX_PACKET_SIZE}之间"));
                context.CloseAsync();
                return;
            }

            // 5. 检查是否收到完整数据包
            int remainingLength = packetLength - ImProtocolConstants.LENGTH_FIELD_LENGTH;
            if (input.ReadableBytes < remainingLength)
            {
                input.ResetReaderIndex(); // 数据不完整，复位等待
                return;
            }

            try
            {
                // 6. 读取消息类型（2字节）
                ushort typeValue = input.ReadUnsignedShort();
                MessageType messageType = (MessageType)typeValue;

                // 7. 读取状态（1字节）
                byte status = input.ReadByte();

                // 8. 读取序列号（4字节）
                uint sequence = (uint)input.ReadInt(); // ReadInt返回int，强制转换为uint

                // 9. 读取消息体
                int bodyLength = packetLength - ImProtocolConstants.FIXED_HEADER_LENGTH;
                byte[] bodyBytes = null;
                if (bodyLength > 0)
                {
                    bodyBytes = new byte[bodyLength];
                    input.ReadBytes(bodyBytes);
                }

                // 10. 构建ImPacket对象
                var packet = new ImPacket
                {
                    Length = packetLength,
                    MessageType = messageType,
                    Status = status,
                    Sequence = sequence,
                    BodyBytes = bodyBytes
                };

                output.Add(packet);
            }
            catch (Exception ex)
            {
                // 11. 解码失败，跳过这个包并记录错误
                input.SkipBytes(remainingLength);
                context.FireExceptionCaught(new DecoderException($"解码ImPacket失败: {ex.Message}", ex));
            }
        }
    }
}
