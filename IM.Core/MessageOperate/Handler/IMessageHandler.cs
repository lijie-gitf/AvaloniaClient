using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.MessageOperate.Handler
{
    /// <summary>
    /// 消息处理器
    /// </summary>
    public interface IMessageHandler
    {
        
        public void RegisterEvent(IEventAggregator eventAggregator);
        public void UnRegisterEvent(IEventAggregator eventAggregator);
    }
}
