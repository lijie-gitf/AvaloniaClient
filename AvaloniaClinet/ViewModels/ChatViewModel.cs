using Avalonia.Threading;
using AvaloniaClinet.Manager;
using AvaloniaClinet.Service;
using IM.Application.IManager;
using IM.Application.IServices;
using IM.Application.Services;
using IM.Core.Helper;
using IM.Core.Protobuf;
using IM.Model.Entity;
using IM.Sqlsugar.Db;
using IMChat;
using Newtonsoft.Json;
using ReactiveUI;
using SqlSugar;
using System;
using System.Collections.Generic;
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






        readonly IChatService _chatService;


        readonly IUserManager _userManager;

        readonly ILocalService _localService;
        public ChatViewModel(IChatService chatService, IUserManager userManager, ILocalService LocalService)
        {

            
            _chatService = chatService;
            _userManager=userManager;
      
            //var josn = "{\"Name\":\"李四\"}";
            //var onk = JsonConvert.DeserializeObject<Test>(josn);

            // 发送消息命令
            var canSendMessage = this.WhenAnyValue(
                x => x.InputText,
                x => x.CurrentSession,
                (text, session) => !string.IsNullOrWhiteSpace(text) && session != null);

            SendMessageCommand = ReactiveCommand.CreateFromTask(SendMessage, canSendMessage);
            _localService = LocalService;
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

            var messageModel = new TextMessageViewModel();
            var messageId = (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).Ticks / TimeSpan.TicksPerMillisecond;
            messageModel.IsSelf = true;
            messageModel.Text = InputText;
            messageModel.Timestamp= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            messageModel.Status = MessageStatus.Sending;
            messageModel.SenderName = _userManager.UserInfo.NickName;
            CurrentSession.AddNewMessage(messageModel);
            var metadata = new MessageMetadata
            {
                Text = InputText,
            };
            var textInput = new IM.Application.Inputs.TextMessageInput
            {
                MessageId = messageId,
                Text = InputText,
                Type = MessageType.ChatMs,
                Metadata= metadata,
                Timestamp = messageModel.Timestamp,
            };
            var ackMsg = await _chatService.SendMessageAsync(textInput, CurrentSession.ReceiverId, CurrentSession.ConversationId);

            if (ackMsg.Success)
            {
                messageModel.Status = MessageStatus.Sent;

                await _localService.AddChatMessagesAsync(new IM.Application.Inputs.AddChatMessagesInput {
                    MessageId = messageId.ToString(),
                    ConversationId = CurrentSession.ConversationId,
                    SenderId = _userManager.UserInfo.UserId,
                    Type = ChatMessageType.Text,
                    Content = InputText,
                    ContentShort = string.Empty,
                    Metadata = metadata,
                    SentTime = textInput.Timestamp
                });
            }
            else
            {
                messageModel.Status = MessageStatus.Failed;
             
       
            }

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
