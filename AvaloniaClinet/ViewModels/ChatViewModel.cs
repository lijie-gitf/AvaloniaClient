using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using DynamicData;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AvaloniaClinet.ViewModels
{

    public class ChatViewModel : ViewModelBase
    {
        /// <summary>
        /// 发送消息
        /// </summary>
        public ReactiveCommand<Unit, Unit> SendMessageCommand { get; }
        public ReactiveCommand<ChatSession, Unit> SwitchSessionCommand { get; }
        public ReactiveCommand<object, Unit> ScrollToItemCommand { get; }
        //public ReactiveCommand<Unit, Unit> LoadMoreCommand { get; }

        /// <summary>
        /// 消息的集合
        /// </summary>

        private ChatSession? _currentSession;
        public ObservableCollection<ChatSession> Sessions { get; } = new();
        public ChatSession? CurrentSession
        {
            get => _currentSession;
            set => this.RaiseAndSetIfChanged(ref _currentSession, value);
        }



        /// <summary>
        /// 输入的消息文本
        /// </summary>
        public string _inputText;
        public string InputText
        {
            get => _inputText;
            set => this.RaiseAndSetIfChanged(ref _inputText, value);
        }

        private ChatControlView _chatControlView;
        public ChatViewModel(ChatControlView chatControlView)
        {
            _listBox=chatControlView.FindControl<ListBox>("MessagesListBox");
            //发送消息后触发事件，跳到最底部
     
            _chatControlView = chatControlView;

      

            // 发送消息命令
            var canSendMessage = this.WhenAnyValue(
                x => x.InputText,
                x => x.CurrentSession,
                (text, session) => !string.IsNullOrWhiteSpace(text) && session != null);

            SendMessageCommand = ReactiveCommand.Create(SendMessage, canSendMessage);

            // 切换会话命令
            //SwitchSessionCommand = ReactiveCommand.Create<ChatSession>(SwitchSession);

        }
        private ListBox _listBox;
        /// <summary>
        /// 跳转到底部
        /// </summary>
        private void ScrollToLatestMessage()
        {

            if (_listBox?.Items != null && _listBox.Items.Count > 0)
            {

                _listBox.ScrollIntoView(_listBox.Items.Count - 1);
            }
        }
        public void SwitchSession(ChatSession session)
        {
            if (session.MessageChange == null)
            {
                session.MessageChange = ScrollToLatestMessage;
            }
          
            //获取当前列表的可视区域

            if (_listBox != null)
            {
               var scrollViewer = _listBox.GetVisualDescendants()
                .OfType<ScrollViewer>()
                .FirstOrDefault();

                if (scrollViewer != null)
                {
                    // 判断是否在底部（允许微小误差）
                    var isAtBottom = scrollViewer.Extent.Height - scrollViewer.Viewport.Height - scrollViewer.Offset.Y < 50;
                    CurrentSession.IsAtBottom = isAtBottom;

                    // 找到第最后一个完全或部分可见的项
                
                    var item = _listBox.GetSelfAndVisualDescendants().Where(x => x.GetType() == typeof(ListBoxItem)).OrderByDescending(x => (x as ListBoxItem).Bounds.Y).FirstOrDefault();
                    if (item.DataContext is MessageViewModel msg)
                    {
                        CurrentSession.FocusedIndex = CurrentSession.Messages.IndexOf(msg);
                        double top = item.Bounds.Y;
                        double height = item.Bounds.Height;
                        double bottom = top + height;
                        CurrentSession.RelativeOffset = scrollViewer.Offset.Y;//记录偏移量

                    }
                      
           
                }



            }
            if (session != null && session != CurrentSession)
            {
                
                CurrentSession = session;
                Console.WriteLine($"切换到会话: {session.Title}, 上次滚动位置: {session.ScrollPosition}");
                if (_listBox != null)
                {
                    var scrollViewer = _listBox.GetVisualDescendants().OfType<ScrollViewer>().FirstOrDefault();
                    if (session.IsAtBottom)
                    {
                        // 延迟执行以确保UI已更新
                        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                        {
                            ScrollToLatestMessage();//跳转到最底部
                        }, Avalonia.Threading.DispatcherPriority.Background);
                        return;

                    }
                    if (scrollViewer != null)
                    {
                        DispatcherTimer.RunOnce(async () =>
                        {
                            int targetIndex = Math.Clamp(session.FocusedIndex, 0, session.Messages.Count - 1);

                            // 第一步：先让目标项进入可视区域
                            _listBox.ScrollIntoView(targetIndex);

                            // 第二步：再次延迟，等待它真正生成
                            await Task.Delay(1);

                            scrollViewer.Offset = new Vector(0, session.RelativeOffset);//还原偏移量


                          

                        }, TimeSpan.FromMilliseconds(50));
                      
                        
                    }
                    

                }
           
            }
        }
        /// <summary>
        /// 发送消息
        /// </summary>
        /// <returns></returns>
        private void SendMessage()
        {
            if (string.IsNullOrWhiteSpace(InputText))
                return;


            if (CurrentSession == null || string.IsNullOrWhiteSpace(InputText))
                return;

            CurrentSession.AddNewMessage(InputText.Trim(), true);
            InputText = string.Empty;

            // 模拟回复
            if (CurrentSession.Messages.Count % 2 == 0)
            {
                var replies = new[]
                {
                    "收到你的消息了！",
                    "这个问题很有意思",
                    "让我想想怎么回答",
                    "可以参考一下文档",
                    "好的，我明白了"
                };

                var random = new Random();
                var reply = replies[random.Next(replies.Length)];
                CurrentSession.AddNewMessage(reply, false);
                // 延迟模拟回复
                //Observable.Timer(TimeSpan.FromSeconds(1))
                //    .Subscribe(_ =>
                //    {
                       
                //    });
            }

            var message = BuilderTextMessage();

            //// 立即显示（乐观更新）
            //Messages.Add(message);
            //InputText = string.Empty;

            //try
            //{
            //    // 实际发送
            //    // await _chatService.SendMessageAsync(message);
            //    message.Status = MessageStatus.Sent;
            //}
            //catch (Exception ex)
            //{
            //    message.Status = MessageStatus.Failed;
            //    // 显示错误提示
            //}
        }

        //public void SwitchSessions(List<TextMessageViewModel> messages)
        //{
        //    this.InputText.Clear();
        //    this.Messages.AddRange(messages);
        //}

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
