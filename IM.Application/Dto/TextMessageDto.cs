using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Dto
{
    public class TextMessageDto: MessageBaseDto
    {

        public override object Content { get => base.Content; set => base.Content = value; }
    }
}
