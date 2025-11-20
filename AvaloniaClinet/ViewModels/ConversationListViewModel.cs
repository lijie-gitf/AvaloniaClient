using DynamicData;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    /// <summary>
    /// 联系人列表
    /// </summary>
    public class ConversationListViewModel : ViewModelBase
    {
      
        private string _avatarText;

        public string AvatarText
        {
            get => _avatarText;
            set => this.RaiseAndSetIfChanged(ref _avatarText, value);
        }

        private DateTime _lastTime;

        public DateTime LastTime
        {
            get => _lastTime;
            set => this.RaiseAndSetIfChanged(ref _lastTime, value);
        }

        private string _lastMessage;
        public string LastMessage
        {
            get => _lastMessage;
            set => this.RaiseAndSetIfChanged(ref _lastMessage, value);

        }
        public bool _hasUnread;
        public bool HasUnread
        {
            get => _hasUnread;
            set => this.RaiseAndSetIfChanged(ref _hasUnread, value);
        }

        private string _name;

        public string Name
        {
            get => _name;
            set => this.RaiseAndSetIfChanged(ref _name, value);
        }

        private long _userId;

        public long UserId
        {
            get => _userId;
            set => this.RaiseAndSetIfChanged(ref _userId, value);
        }



    }
}
