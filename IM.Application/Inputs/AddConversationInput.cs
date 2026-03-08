using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Inputs
{
    public class AddConversationInput
    {
        public string ConversationId { get; set; }

        public ConversationType Type { get; set; }

        public long CreateUserId { get; set; }
    }
}
