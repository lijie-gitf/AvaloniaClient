using Avalonia.Threading;
using AvaloniaClinet.Common;
using AvaloniaClinet.Manager;
using AvaloniaClinet.Service;
using Dm;
using IM.Application.IManager;
using IM.Application.Inputs;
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
using System.IO;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AvaloniaClinet.ViewModels
{

    public class ChatViewModel : ViewModelBase
    {
        /// <summary>
        /// 发送消息
        /// </summary>
        //public ReactiveCommand<Unit, Unit> SendMessageCommand { get; }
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

        readonly IUploadService _uploadService; 
        public ChatViewModel(IChatService chatService, IUserManager userManager, ILocalService LocalService, IUploadService uploadService)
        {

            
            _chatService = chatService;
            _userManager=userManager;
            _uploadService = uploadService;
                  //var josn = "{\"Name\":\"李四\"}";
                  //var onk = JsonConvert.DeserializeObject<Test>(josn);

            // 发送消息命令
                  var canSendMessage = this.WhenAnyValue(
                x => x.InputText,
                x => x.CurrentSession,
                (text, session) => !string.IsNullOrWhiteSpace(text) && session != null);

            //SendMessageCommand = ReactiveCommand.CreateFromTask(SendMessage, canSendMessage);
            _localService = LocalService;
            // 切换会话命令
            //SwitchSessionCommand = ReactiveCommand.Create<ChatSession>(SwitchSession);

        }

     
        /// 发送消息
        /// </summary>
        /// <returns></returns>
        public async Task SendMessage(MessageSentEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(e.Message) && (e.Attachments==null || e.Attachments.Count<=0))
                return;


            if (CurrentSession == null)
                return;

            if (e.Attachments == null || e.Attachments.Count <= 0)
            {
                var messageModel = new TextMessageViewModel();
                var messageId = (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).Ticks / TimeSpan.TicksPerMillisecond;
                messageModel.IsSelf = true;
                messageModel.Text = InputText;
                messageModel.Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                messageModel.Status = MessageStatus.Sending;
                messageModel.SenderName = _userManager.UserInfo.NickName;
                CurrentSession.AddNewMessage(messageModel);
                var metadata = new MessageMetadata
                {
                    Text = e.Message,
                };
                var textInput = new IM.Application.Inputs.TextMessageInput
                {
                    MessageId = messageId,
                    Text = e.Message,
                    Type = MessageType.ChatMs,
                    Metadata = metadata,
                    Timestamp = messageModel.Timestamp,
                };
                var ackMsg = await _chatService.SendMessageAsync(textInput, CurrentSession.ReceiverId, CurrentSession.ConversationId);

                if (ackMsg.Success)
                {
                    messageModel.Status = MessageStatus.Sent;

                    await _localService.AddChatMessagesAsync(new IM.Application.Inputs.AddChatMessagesInput
                    {
                        MessageId = messageId.ToString(),
                        ConversationId = CurrentSession.ConversationId,
                        SenderId = _userManager.UserInfo.UserId,
                        Type = ChatMessageType.Text,
                        Content = e.Message,
                        ContentShort = string.Empty,
                        Metadata = metadata,
                        SentTime = textInput.Timestamp
                    });
                }
                else
                {
                    messageModel.Status = MessageStatus.Failed;


                }
            }
            else {
                var images = e.Attachments.Where(x => x.Type == AttachmentType.Image).ToList();

                if (images.Count > 0)
                {
                    foreach (var image in images)
                    {
                        using (var stram = File.OpenRead(image.FilePath))
                        {
                            var extension = Path.GetExtension(image.FilePath).ToLowerInvariant();
                            var tup =await ImageHelper.CompressImageAsync(stram, extension);
                            var uploadImageInput = new UploadImageInput();
      
                            //保存原图
                            var imageDir = Path.Combine(StorageManagement.StoragePathBase, "ChatFile");
                            var imaeName=Guid.NewGuid().ToString();
                            if (!Directory.Exists(imageDir))
                            {
                                Directory.CreateDirectory(imageDir);
                            }
                            var imagePath = Path.Combine(StorageManagement.StoragePathBase, "ChatFile", $"{imaeName}{extension}");
                            File.Copy(image.FilePath,imagePath);

                            uploadImageInput.FilePath = imagePath;
                            if (tup.Item1)
                            {
                                //保存缩略图
                                var compImageName = Guid.NewGuid().ToString();
                                 var compImagePath = Path.Combine(StorageManagement.StoragePathBase, "ChatFile", $"{compImageName}{extension}");
                                uploadImageInput.IsCompress = true;
                                File.WriteAllBytes(compImagePath, tup.Item2);
                                uploadImageInput.ThumbnailPath = compImagePath;
                            }
                          var dto= await _uploadService.UploadImageAsync(uploadImageInput);
                        }
                 
                    }
                
                }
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
