using AvaloniaClinet.Service;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public class UserChatControlViewModel: ViewModelBase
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
            ConversationsMessages.Add(new ConversationListViewModel { UserId = 0, Name = "张三", AvatarText = "头像", LastTime = DateTime.Now, LastMessage = "消息1" });

            ConversationsMessages.Add(new ConversationListViewModel { UserId = 1, Name = "李四", AvatarText = "头像", LastTime = DateTime.Now, LastMessage = "消息1" });

            ConversationsMessages.Add(new ConversationListViewModel { UserId = 2, Name = "王五", AvatarText = "头像", LastTime = DateTime.Now, LastMessage = "消息1" });
        }

        public void NavigateTo<T>() where T : ViewModelBase
        {
            CurrentPage = _navigationService.NavigateTo<T>();
        }
    }
}
