using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Events
{
    /// <summary>
    /// sokent连接状态改变事件，在其它组件对其订阅
    /// </summary>
    public class ConnectionStatusChangedEvent<T> : PubSubEvent<T> where T : IMessage
    {
    }
}
