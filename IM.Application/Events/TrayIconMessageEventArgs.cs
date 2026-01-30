using IM.Application.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Events
{
    /// <summary>
    /// 托盘处理事件参数
    /// </summary>
    public class TrayIconMessageEventArgs: EventArgs
    {
        public TrayIconMessageDto Data { get; set; }
    }
}
