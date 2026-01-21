using DotNetty.Transport.Channels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Client
{
    /// <summary>
    /// socket客户端处理器
    /// </summary>
    public class SocketClientBuilder
    {
        List<Type> types = new List<Type>();

        public void AddHandler<T>() where T : IChannelHandler
        {
            types.Add(typeof(T));
        }

        public List<Type> GetChannels()
            => types;
    }
}
