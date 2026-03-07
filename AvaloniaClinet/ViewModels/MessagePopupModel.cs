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
    public class MessagePopupModel: MessagePopupBase
    {
        /// <summary>
        /// 会话id
        /// </summary>
        public string ConversationId { get; set; }



       

        /// <summary>
        /// 未读数量
        /// </summary>

        private int _unreadCount;

        public int UnreadCount
        {
            get => _unreadCount;

            set => this.RaiseAndSetIfChanged(ref _unreadCount, value);
        }

    }
}
