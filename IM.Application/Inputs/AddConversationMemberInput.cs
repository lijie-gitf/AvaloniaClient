using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Inputs
{
    public class AddConversationMemberInput
    {
        public string ConversationId { get; set; }

        public long UserId { get; set; }

        public string Alias { get; set; }

        public string CustomAvatar { get; set; }

        public string ServerCustomAvatar { get; set; }
    }
}
