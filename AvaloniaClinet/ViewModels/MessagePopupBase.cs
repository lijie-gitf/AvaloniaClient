using IMChat;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public class MessagePopupBase: ViewModelBase
    {
        /// <summary>
        /// 标题
        /// </summary>
        private string _title;

        public string Title
        {
            get => _title;

            set => this.RaiseAndSetIfChanged(ref _title, value);
        }
        /// <summary>
        /// 最新消息
        /// </summary>
        private string _latestMessage;

        public string LatestMessage
        {

            get => _latestMessage;

            set => this.RaiseAndSetIfChanged(ref _latestMessage, value);
        }

        /// <summary>
        /// 消息类型
        /// </summary>
        public MessageType MessageType { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        private DateTime _time;
        public DateTime Time
        {
            get => _time;

            set => this.RaiseAndSetIfChanged(ref _time, value);
        }
    }
}
