using Avalonia.Controls;
using Avalonia.Threading;
using AvaloniaClinet.ViewModels;
using IM.Application.Events;
using IM.Core.Events;
using Prism.Events;
using Prism.Ioc;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace AvaloniaClinet
{
    public class ChatSession : ReactiveObject
    {
      
        /// <summary>
        /// 会话id
        /// </summary>
        public string ConversationId { get; set; }


        public long ReceiverId { get; set; }

        // 用于保存恢复状态的字段
        public object AnchorItem { get; set; }         // 锚点数据项
        public int FocusedIndex { get; set; }     // 用户正在看的那条消息索引（如最近可见的消息）
        public double RelativeOffset { get; set; } // 它距离可视区域顶部的比例（0 = 顶部，0.5 = 中间，1 = 底部）

        public double? RelativePositionInCache { get; set; }

        public double ViewportHeight { get; set; }
        public bool IsAtBottom { get; set; }      // 是否在底部（用于新消息自动滚动）

        public long RecordTimestamp { get; set; }

        public bool IsRecord { get; set; }  //是否记录过位置，第一次加载后就改为true，后续改数据库存储，从数据库第一次取出时，代表没有记录

        private double _scrollPosition;

        public string SessionId { get; set; }
        public string Title { get; set; }

        private ObservableCollection<MessageViewModel> _message=new ObservableCollection<MessageViewModel>();
       

        public ObservableCollection<MessageViewModel> Messages
         {
            get => _message;
            set => this.RaiseAndSetIfChanged(ref _message, value);
        }


        public ChatSession()
        {
            //Messages.CollectionChanged += (e, args) =>
            //{
            //    Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            //    {
            //        if (args.NewItems != null && args.NewItems.Count > 0)
            //        {
            //            if (MessageChange != null)
            //            {
            //                MessageChange.Invoke();
            //                Console.WriteLine("会话集合改变");
            //            }

            //        }

            //    });

            //};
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


            // 恢复标志，避免重复触发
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
        public void AddNewMessage(MessageViewModel viewModel)
        {
            Dispatcher.UIThread.Post(() =>
            {
                Messages.Add(viewModel);

                var eventAggregator = App.Current.Container.Resolve<IEventAggregator>();
                eventAggregator.GetEvent<UiEvent<SendMessageAfterEventArgs>>().Publish(new SendMessageAfterEventArgs
                {

                });//触发滚动到底部事件
            });
       ;
        }

        public void AddNewMessageRange(List<MessageViewModel> viewModels)
        {
            Dispatcher.UIThread.Post(() =>
            {
                Messages.AddRange(viewModels);

                var eventAggregator = App.Current.Container.Resolve<IEventAggregator>();
                eventAggregator.GetEvent<UiEvent<SendMessageAfterEventArgs>>().Publish(new SendMessageAfterEventArgs
                {

                });//触发滚动到底部事件
            });
            ;
        }
    }
}
