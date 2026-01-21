using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Events
{
    /// <summary>
    /// 消息接收事件，在sokent收到消息后触发，在聊天组件中对其订阅
    /// </summary>
    public class MessageReceivedEvent<T> : PubSubEvent<T> where T : IMessage
    {

    }
}
