using IM.Core.Srver.Handler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Client
{
    internal static class ClientExtenstions
    {
        /// <summary>
        /// 配置客户端Handler处理器
        /// </summary>
        /// <param name="builder"></param>
        internal static SocketClientBuilder HandlerInit(this SocketClientBuilder builder)
        {
            builder.AddHandler<ClientConnectHandler>();//心跳检测处理器
            builder.AddHandler<EchoClientHandler>();//消息处理器
            return builder;
        }
    }
}
