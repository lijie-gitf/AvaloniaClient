using Avalonia.Controls;
using AvaloniaClinet.Manager;
using AvaloniaClinet.Model;
using AvaloniaClinet.Service;
using IM.Application.Dto;
using IM.Application.Events;
using IM.Application.IManager;
using IM.Application.Publishers;
using IM.Model.Entity;
using IM.Shared.Enums;
using Oracle.ManagedDataAccess.Types;
using Prism.Ioc;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public class UserChatControlViewModel : ViewModelBase
    {
       
        /// <summary>
        /// 当前导航的页面
        /// </summary>
        private ViewModelBase _currentPgae;
        public ViewModelBase CurrentPage
        {
            get => _currentPgae;

            set => this.RaiseAndSetIfChanged(ref _currentPgae, value);

        }

        /// <summary>
        /// 选中的会话
        /// </summary>
        private long? _selectIndex;
        public long? SelectIndex
        {
            get => _selectIndex;

            set => this.RaiseAndSetIfChanged(ref _selectIndex, value);

        }
        /// <summary>
        /// 会话列表集合
        /// </summary>
        public ObservableCollection<ConversationListViewModel> ConversationsMessages { get; } = new ObservableCollection<ConversationListViewModel>();


        private readonly INavigationService _navigationService;

        private ChatViewModel _chatViewModel;

        public ChatViewModel ChatViewModel => _chatViewModel;

        private readonly IChatMessagePublisher _publisher;

        private readonly IUserManager _userManager;



        // 加载成功命令
        public ReactiveCommand<ImageLoadedCommandParameter, Unit> AvatarLoadedCommand { get; }

        public ReactiveCommand<ImageLoadedCommandParameter, Unit> AvatarFailedCommand { get; }

        public UserChatControlViewModel(INavigationService navigationService, ChatViewModel chatViewModel, IUserManager userManager, IChatMessagePublisher publisher)
        {
            _navigationService = navigationService;
            _chatViewModel = chatViewModel;

            _publisher = publisher;
            _userManager= userManager;
            _publisher.SubscribeConversation(AddConversationAsync);
            _publisher.SubscribeChatMessage(AddChatMessageAsync);
            AvatarLoadedCommand = ReactiveCommand.CreateFromTask<ImageLoadedCommandParameter>(async (p) =>
            {
                if (p.Success)
                {
                    if (p.LoadStatus == ImageLoadStatus.Loaded)
                    {
                        var userId = (long)p.CommandParameter;
                        
                    }
                }
                Console.WriteLine(p);

            });
            AvatarFailedCommand = ReactiveCommand.CreateFromTask<ImageLoadedCommandParameter>((p) =>
            {
                Console.WriteLine(p);
                return Task.CompletedTask;
            });
        }

        public void NavigateTo<T>() where T : ViewModelBase
        {
            CurrentPage = _navigationService.NavigateTo<T>();
        }


        #region 辅助方法
        /// <summary>
        /// 新增会话
        /// </summary>
        /// <param name="dto"></param>
        public Task AddConversationAsync(object obj, ConversationEventArgs dto)
        {
            ConversationsMessages.Add(new ConversationListViewModel
            {
                ConversationId= dto.Data.ConversationId,
                AvatarLocalPath = dto.Data.AvatarLocalPath,
                LastTime = dto.Data.LastTime,
                UserId = dto.Data.UserId,
                LastMessage = dto.Data.LastMessage,
                UnreadCount = 0
            });
            return Task.CompletedTask;
        }

        /// <summary>
        /// 列表新增消息
        /// </summary>
        /// <param name="dto"></param>
        public Task AddChatMessageAsync(object obj, ChatMessageEventArgs<MessageBaseDto> dto)
        {
            var chatMessages = this.ConversationsMessages.FirstOrDefault(x =>x.ConversationId==dto.Data.ConversationId);
            if (chatMessages != null)
            {
                chatMessages.ChatSession.Messages.Add(new TextMessageViewModel
                {
                    Timestamp = dto.Data.Timestamp,
                    SenderName= dto.Data.SenderName,
                    IsSelf=false,
                    Status= MessageStatus.Delivered,
                    Text=(string)dto.Data.Content
                });
               
            }
            return Task.CompletedTask;
        }

        #endregion
    }
}
