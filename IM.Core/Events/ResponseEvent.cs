using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Events
{
    /// <summary>
    /// 定义消息返回事件类型，继承PubSubEvent，在socket发送消息后处理，比如判断消息是否成功发送到服务器
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ResponseEvent<T> : PubSubEvent<T> where T : IMessage
    {
    }
}
