using AvaloniaClinet.ViewModels;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet
{
    public class ChatSession: ReactiveObject
    {
        private double _scrollPosition;
        public string SessionId { get; set; }
        public string Title { get; set; }
        public ObservableCollection<MessageViewModel> Messages { get; set; } = new();

        private double _hegiht;
        public double Hegiht
        {
            get => _hegiht;
            set => this.RaiseAndSetIfChanged(ref _hegiht, value);
        }

        public double ScrollPosition
        {
            get => _scrollPosition;
            set => this.RaiseAndSetIfChanged(ref _scrollPosition, value);
        }
        // 添加示例消息
        public void AddSampleMessages()
        {
            for (int i = 1; i <= 50; i++)
            {
                Messages.Add(new TextMessageViewModel
                {
                    Text = $"这是会话 {Title} 的第 {i} 条消息",
                    IsSelf = i % 2 == 0
                });
            }
        }

        // 添加新消息
        public void AddNewMessage(string content, bool isSentByMe = true)
        {
            Messages.Add(new TextMessageViewModel
            {
                Text = content,
                IsSelf = isSentByMe
            });
        }
    }
}
