using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Dto
{
    /// <summary>
    /// 
    /// </summary>
    public class ChatSessionDto
    {
        public string ConversationId { get; set; }

        public long ReceiverId { get; set; }

        public List<MessageBaseDto> Messages { get; set; }= new List<MessageBaseDto>();

    }
}
