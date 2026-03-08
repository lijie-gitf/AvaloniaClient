using IM.Application.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Events
{
    public class ReplyFriendEventArgs : EventArgs 
    {
        public ReplyFriendDto Data { get; set; }
    }
}
