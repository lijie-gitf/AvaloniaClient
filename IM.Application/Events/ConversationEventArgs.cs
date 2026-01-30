using IM.Application.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Events
{
    /// <summary>
    /// 会话列表事件参数
    /// </summary>
    public class ConversationEventArgs: EventArgs
    {
        public ConversationListDto Data { get; set; }
    }
}
