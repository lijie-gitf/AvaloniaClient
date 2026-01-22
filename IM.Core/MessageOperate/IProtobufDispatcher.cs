using IM.Core.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.MessageOperate
{
    /// <summary>
    /// 消息分发器
    /// </summary>
    public interface IProtobufDispatcher
    {
        void SendMessage(ImPacket packet);
    }

    public interface IServer
    {
        void Start();
    }
}
