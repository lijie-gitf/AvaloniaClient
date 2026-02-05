using IMChat;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    /// <summary>
    /// 托盘列表
    /// </summary>
    public class MessagePopupModel: ViewModelBase
    {
        /// <summary>
        /// 会话id
        /// </summary>
        public string ConversationId { get; set; }

        /// <summary>
        /// 消息类型
        /// </summary>
        public MessageType MessageType { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        private string _title;

        public string Title {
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
        /// 未读数量
        /// </summary>

        private int _unreadCount;

        public int UnreadCount
        {
            get => _unreadCount;

            set => this.RaiseAndSetIfChanged(ref _unreadCount, value);
        }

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
