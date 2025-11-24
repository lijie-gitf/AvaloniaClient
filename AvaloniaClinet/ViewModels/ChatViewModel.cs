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
        public ChatViewModel()
        {
          
            // 发送消息命令
            var canSendMessage = this.WhenAnyValue(
                x => x.InputText,
                x => x.CurrentSession,
                (text, session) => !string.IsNullOrWhiteSpace(text) && session != null);

            SendMessageCommand = ReactiveCommand.Create(SendMessage, canSendMessage);

            // 切换会话命令
            //SwitchSessionCommand = ReactiveCommand.Create<ChatSession>(SwitchSession);

        }

        public void SwitchSession(ChatSession session)
        {
            if (session != null && session != CurrentSession)
            {
               
                Console.WriteLine($"切换到会话: {session.Title}, 上次滚动位置: {session.ScrollPosition}");
                CurrentSession = session;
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
