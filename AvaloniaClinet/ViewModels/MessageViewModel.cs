using IMChat;
using ReactiveUI;
using System;

namespace AvaloniaClinet.ViewModels
{
    public abstract class MessageViewModel : ViewModelBase
    {
        /// <summary>
        /// 发送时间
        /// </summary>
        public long Timestamp { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();



        /// <summary>
        /// 发送者
        /// </summary>
        public string SenderName { get; set; }


        /// <summary>
        /// 消息发送状态
        /// </summary>
        private MessageStatus _status;
        public MessageStatus Status
        {
            get => _status;
            set => this.RaiseAndSetIfChanged(ref _status, value);
        }

        /// <summary>
        /// 消息类型
        /// </summary>
        public MessageType Type { get; set; }

        /// <summary>
        /// 是否自己发送的消息
        /// </summary>
        public bool IsSelf { get; set; } = true;

        /// <summary>
        /// 时间戳显示隐藏
        /// </summary>

        private bool _istVisibleTimestamp;

        public bool IstVisibleTimestamp
        {
            get => _istVisibleTimestamp;
            set => this.RaiseAndSetIfChanged(ref _istVisibleTimestamp, value);
        }
    }
}
