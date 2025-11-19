using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public class TextMessageViewModel : MessageViewModel
    {
        
        /// <summary>
        /// 时间戳显示隐藏
        /// </summary>

        private bool _istVisibleTimestamp;
  
        public bool IstVisibleTimestamp
        {
            get => _istVisibleTimestamp;
            set => this.RaiseAndSetIfChanged(ref _istVisibleTimestamp, value);
        }
        public string Text { get; set; }

        public MessageStatus Status { get; set; }
    }
}
