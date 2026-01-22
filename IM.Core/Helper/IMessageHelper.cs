using Google.Protobuf;
using IM.Core.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Helper
{
    public interface IMessageHelper
    {
        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        Task<bool> SendMessage(ImPacket request);

        /// <summary>
        /// 发送消息并获取相应消息
        /// </summary>
        /// <param name="message"></param>
        /// <typeparam name="T">想要获取的相应消息</typeparam>
        /// <returns></returns>
        Task<T?> SendMessageWithResponse<T>(ImPacket request) where T : IMessage;

        Task<T?> SendMessageWithResponse<T>(ImPacket request, TimeSpan MaxTime,
            CancellationTokenSource? cancellationTokenSource = null) where T : IMessage;
    }
}
