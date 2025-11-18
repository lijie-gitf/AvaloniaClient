using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public class TextMessageViewModel : MessageViewModel
    {
        public string Text { get; set; }

        public MessageStatus Status { get; set; }
    }
}
