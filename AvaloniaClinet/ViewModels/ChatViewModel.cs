using AvaloniaClinet.Manager;
using AvaloniaClinet.Service;
using IM.Application.IManager;
using IM.Application.IServices;
using IM.Core.Helper;
using IM.Core.Protobuf;
using IM.Model.Entity;
using IM.Sqlsugar.Db;
using IMChat;
using Newtonsoft.Json;
using ReactiveUI;
using SqlSugar;
using System;
using System.Reactive;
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





        private Repository<Test> _repository;

        readonly IChatService _chatService;

        readonly IUserManager _userManager;
        public ChatViewModel(Repository<Test> repository, IChatService chatService, IUserManager userManager)
        {
            _repository=repository;

            _chatService = chatService;
            _userManager=userManager;
            //var josn = "{\"Name\":\"李四\"}";
            //var onk = JsonConvert.DeserializeObject<Test>(josn);
            _repository.Insert(new Test { Name = "张三" });//在实体创建时就通过雪花算法给id赋值了，否则使用InsertReturnSnowflakeId
            // 发送消息命令
            var canSendMessage = this.WhenAnyValue(
                x => x.InputText,
                x => x.CurrentSession,
                (text, session) => !string.IsNullOrWhiteSpace(text) && session != null);

            SendMessageCommand = ReactiveCommand.CreateFromTask(SendMessage, canSendMessage);

            // 切换会话命令
            //SwitchSessionCommand = ReactiveCommand.Create<ChatSession>(SwitchSession);

        }

        /// 发送消息
        /// </summary>
        /// <returns></returns>
        public async Task SendMessage()
        {
            if (string.IsNullOrWhiteSpace(InputText))
                return;


            if (CurrentSession == null || string.IsNullOrWhiteSpace(InputText))
                return;


            var ackMsg= await _chatService.SendMessageAsync(new IM.Application.Inputs.TextMessageInput { 
               Text=InputText,
               Type= MessageType.ChatMs
            }, CurrentSession.ReceiverId, CurrentSession.ConversationId);

            MessageViewModel message = null;
            if (!ackMsg.Success)
            {
                message = BuilderTextMessage(MessageStatus.Failed);
               
            }
            else {
                message = BuilderTextMessage(MessageStatus.Sending);
            }
            CurrentSession.AddNewMessage(InputText.Trim(), true);
            this.InputText = string.Empty;
       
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
        private TextMessageViewModel BuilderTextMessage(MessageStatus status)
        {
            var senderName = string.Empty;
            if (_userManager.UserInfo.UserId== 0)
            {
                senderName = "张三";
            }
            else if (_userManager.UserInfo.UserId == 1)
            {
                senderName = "李四";
            }
            else if (_userManager.UserInfo.UserId == 2)
            {
                senderName = "王五";
            }


            var message = new TextMessageViewModel
            {
                SenderName = senderName,
                Type = MessageType.ChatMs,
                Status = status,
                Text = InputText
            };
            return message;
        }
    }
}
