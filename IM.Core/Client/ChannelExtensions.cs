using DotNetty.Buffers;
using DotNetty.Transport.Channels;
using Google.Protobuf;
using IM.Core.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Client
{
    public static class ChannelExtensions
    {
        public static async Task WriteAndFlushProtobufAsync(this IChannel channel, IMessage message)
        {
            byte[] bytes = ProtobufHelper.Serialize(message);
            await channel.WriteAndFlushAsync(Unpooled.CopiedBuffer(bytes));
        }
    }
}
