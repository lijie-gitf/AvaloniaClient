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
        public ReactiveCommand<Unit, Unit> SendMessageCommand { get; }
        //public ReactiveCommand<Unit, Unit> LoadMoreCommand { get; }
        public ObservableCollection<MessageViewModel> Messages { get; } = new ObservableCollection<MessageViewModel>();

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

        private async Task SendMessageAsync()
        {
            if (string.IsNullOrWhiteSpace(InputText))
                return;

            var message = new TextMessageViewModel
            {
            SenderName="张三",
              Text= InputText
            };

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
    }
}
