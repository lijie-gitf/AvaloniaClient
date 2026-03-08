using IM.Core.Helper;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    /// <summary>
    /// 联系人列表
    /// </summary>
    public class ConversationListViewModel : ViewModelBase
    {
        /// <summary>
        /// 会话id
        /// </summary>
        public string ConversationId { get; set; }


        /// <summary>
        /// 本地头像地址
        /// </summary>
        private string _avatarLocalPath;
        public string AvatarLocalPath
        {

            get => _avatarLocalPath;
            set {
              
                this.RaiseAndSetIfChanged(ref _avatarLocalPath, value);
       
            }
        }


        /// <summary>
        /// 头像
        /// </summary>
        private string _avatarUrl;

        public string AvatarUrl
        {
            get => _avatarUrl;
            set => this.RaiseAndSetIfChanged(ref _avatarUrl, value);
        }

        /// <summary>
        /// 最新消息时间
        /// </summary>
        private DateTime _lastTime;

        public DateTime LastTime
        {
            get => _lastTime;
            set => this.RaiseAndSetIfChanged(ref _lastTime, value);
        }

        /// <summary>
        /// 最新消息
        /// </summary>
        private string _lastMessage;
        public string LastMessage
        {
            get => _lastMessage;
            set => this.RaiseAndSetIfChanged(ref _lastMessage, value);

        }
  

        /// <summary>
        /// 未读数量
        /// </summary>

        private int _unreadCount;
        public int UnreadCount
        {
            get => _unreadCount;

            set => this.RaiseAndSetIfChanged(ref _unreadCount, value);
        }
        /// <summary>
        /// 会话名称
        /// </summary>
        private string _name;

        public string Name
        {
            get => _name;
            set => this.RaiseAndSetIfChanged(ref _name, value);
        }

        /// <summary>
        /// 用户id
        /// </summary>
        private long _userId;

        public long UserId
        {
            get => _userId;
            set => this.RaiseAndSetIfChanged(ref _userId, value);
        }
        /// <summary>
        /// 对应的会话
        /// </summary>
        private ChatSession _chatSession=new ChatSession();
        public ChatSession ChatSession
        {
            get => _chatSession;
            set => this.RaiseAndSetIfChanged(ref _chatSession, value);
        }

        /// <summary>
        /// 是否有未读(计算属性)
        /// </summary>
        public ObservableAsPropertyHelper<bool> _hasUnread;
        public bool HasUnread => _hasUnread.Value;

        public ConversationListViewModel()
        {
            //监听未读数量，变更是否未读
            this.WhenAnyValue(x => x.UnreadCount).Select(x => UnreadCount > 0)
                 .ToProperty(this, x => x.HasUnread, out _hasUnread);
   

        }

    }
}
