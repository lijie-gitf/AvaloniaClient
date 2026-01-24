using AvaloniaClinet.Service;
using Oracle.ManagedDataAccess.Types;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;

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

      

        public UserChatControlViewModel(INavigationService navigationService, ChatViewModel chatViewModel)
        {
            _navigationService = navigationService;
            _chatViewModel = chatViewModel;
            ConversationsMessages.Add(new ConversationListViewModel { UserId = 0, UnreadCount=0, Name = "张三", AvatarText = "头像", LastTime = DateTime.Now, LastMessage = "消息1" });

            ConversationsMessages.Add(new ConversationListViewModel { UserId = 1, UnreadCount = 10, Name = "李四", AvatarText = "头像", LastTime = DateTime.Now, LastMessage = "消息1" });

            ConversationsMessages.Add(new ConversationListViewModel { UserId = 2, UnreadCount=100, Name = "王五", AvatarText = "头像", LastTime = DateTime.Now, LastMessage = "消息1" });
        }

        public void NavigateTo<T>() where T : ViewModelBase
        {
            CurrentPage = _navigationService.NavigateTo<T>();
        }
    }
}
