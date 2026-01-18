using AvaloniaClinet.Service;
using IM.Model.Entity;
using IM.Sqlsugar.Db;
using Newtonsoft.Json;
using ReactiveUI;
using SqlSugar;
using System;
using System.Reactive;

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




        private ISqlSugarClient _sqlSugarClient;

        private Repository<Test> _repository;
        public ChatViewModel(ISqlSugarClient sqlSugarClient, Repository<Test> repository)
        {
            _repository=repository;
            _sqlSugarClient = sqlSugarClient;
            _sqlSugarClient.DbMaintenance.CreateDatabase();


            _sqlSugarClient.DbMaintenance.CreateDatabase();//建库
            _sqlSugarClient.CodeFirst.InitTables<Conversations>();//建表
            _sqlSugarClient.CodeFirst.InitTables<ConversationMembers>();//建表
            _sqlSugarClient.CodeFirst.InitTables<Test>();//建表
            //var josn = "{\"Name\":\"李四\"}";
            //var onk = JsonConvert.DeserializeObject<Test>(josn);
            _repository.Insert(new Test { Name = "张三" });//在实体创建时就通过雪花算法给id赋值了，否则使用InsertReturnSnowflakeId
            // 发送消息命令
            var canSendMessage = this.WhenAnyValue(
                x => x.InputText,
                x => x.CurrentSession,
                (text, session) => !string.IsNullOrWhiteSpace(text) && session != null);

            SendMessageCommand = ReactiveCommand.Create(SendMessage, canSendMessage);

            // 切换会话命令
            //SwitchSessionCommand = ReactiveCommand.Create<ChatSession>(SwitchSession);

        }

        /// 发送消息
        /// </summary>
        /// <returns></returns>
        public void SendMessage()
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
