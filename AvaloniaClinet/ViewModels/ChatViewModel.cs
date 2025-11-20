using DynamicData;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{

    public class ChatViewModel : ViewModelBase
    {
        /// <summary>
        /// 发送消息
        /// </summary>
        public ReactiveCommand<Unit, Unit> SendMessageCommand { get; }
        //public ReactiveCommand<Unit, Unit> LoadMoreCommand { get; }

        /// <summary>
        /// 消息的集合
        /// </summary>
        public ObservableCollection<MessageViewModel> Messages { get; } = new ObservableCollection<MessageViewModel>();

        /// <summary>
        /// 输入的消息文本
        /// </summary>
        public string _inputText;
        public string InputText
        {
            get => _inputText;
            set => this.RaiseAndSetIfChanged(ref _inputText, value);
        }
        public ChatViewModel()
        {
            SendMessageCommand = ReactiveCommand.CreateFromTask(SendMessageAsync);

        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <returns></returns>
        private async Task SendMessageAsync()
        {
            if (string.IsNullOrWhiteSpace(InputText))
                return;

            var message = BuilderTextMessage();

            // 立即显示（乐观更新）
            Messages.Add(message);
            InputText = string.Empty;

            try
            {
                // 实际发送
                // await _chatService.SendMessageAsync(message);
                message.Status = MessageStatus.Sent;
            }
            catch (Exception ex)
            {
                message.Status = MessageStatus.Failed;
                // 显示错误提示
            }
        }

        public void SwitchSessions(List<TextMessageViewModel> messages)
        {
            this.Messages.Clear();
            this.Messages.AddRange(messages);
        }

        /// <summary>
        /// 构造图文消息
        /// </summary>
        /// <returns></returns>
        private TextMessageViewModel BuilderTextMessage()
        {
            var message = new TextMessageViewModel
            {
                SenderName = "张三",
                Type = MessageType.Text,
                Status = MessageStatus.Sent,
                Text = InputText
            };
            return message;
        }
    }
}
