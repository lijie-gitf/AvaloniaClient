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

        public int FocusedIndex { get; set; }     // 用户正在看的那条消息索引（如最近可见的消息）
        public double RelativeOffset { get; set; } // 它距离可视区域顶部的比例（0 = 顶部，0.5 = 中间，1 = 底部）
        public bool IsAtBottom { get; set; }      // 是否在底部（用于新消息自动滚动）

        private double _scrollPosition;
        public string SessionId { get; set; }
        public string Title { get; set; }

        public ObservableCollection<MessageViewModel> Messages { get; set; } = new();

        public Action MessageChange;

        public ChatSession()
        {
            Messages.CollectionChanged += (e, args) =>
            {
                Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                {
                    if (args.NewItems != null && args.NewItems.Count > 0)
                    {
                        if (MessageChange != null)
                        {
                            MessageChange.Invoke();
                            Console.WriteLine("会话集合改变");
                        }
                      
                    }
                     
                });
             
            };
        }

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
