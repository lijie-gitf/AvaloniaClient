using IM.Application.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Events
{
    /// <summary>
    /// 聊天消息事件参数
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ChatMessageEventArgs<T>: EventArgs where T: MessageBaseDto
    {
        public T Data { get; set; }
    }
}
