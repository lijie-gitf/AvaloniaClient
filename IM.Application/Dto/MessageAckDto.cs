using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Dto
{
    public class MessageAckDto
    {
        public string MessageId { get; set; }

        public bool Success { get; set; }

        public long ServerTime { get; set; }

        public string ErrorMessage { get; set; }

    }
}
