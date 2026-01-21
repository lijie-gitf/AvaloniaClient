using DotNetty.Transport.Channels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Client
{
    /// <summary>
    /// socket客户端
    /// </summary>
    public interface ISocketClient
    {
        /// <summary>
        /// 是否连接
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// chanel管道
        /// </summary>
        IChannel? Channel { get; }

        /// <summary>
        /// 启动socket
        /// </summary>
        /// <returns></returns>
        Task Start();

        /// <summary>
        /// 停止socket连接
        /// </summary>
        /// <returns></returns>
        Task Stop();

        /// <summary>
        /// socket地址变化
        /// </summary>
        /// <returns></returns>
        Task ChangeAddress();
    }
}
