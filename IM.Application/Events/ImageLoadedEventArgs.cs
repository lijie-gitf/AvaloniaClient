using IM.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Events
{
    public class ImageLoadedEventArgs : EventArgs
    {
        public string ImageUrl { get; set; }
        public bool LoadSuccess { get; set; }
        public string Message { get; set; }
        public ImageLoadStatus LoadStatus { get; set; }
    }
}
