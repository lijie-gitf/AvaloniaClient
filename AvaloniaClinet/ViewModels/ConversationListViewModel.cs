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
    public class ConversationListViewModel : ViewModelBase
    {
        public ChatViewModel chatViewModel;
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

        /// <summary>
        /// 发送消息
        /// </summary>
        public ReactiveCommand<long, Unit> SwitchConvers { get; }
        //Dictionary<long, List<TextMessageViewModel>> keyValuePairs = new Dictionary<long, List<TextMessageViewModel>>();//测试数据
        public ConversationListViewModel()
        {
            SwitchConvers = ReactiveCommand.CreateFromTask<long>(SwitchConversAsync);

        //    keyValuePairs.Add(0, new List<TextMessageViewModel>() {
        //new TextMessageViewModel{Text="张三消息1",SenderName="张三",Status=MessageStatus.Sent,Type=MessageType.Text },
        // new TextMessageViewModel{Text="张三消息2",SenderName="张三",Status=MessageStatus.Sent,Type=MessageType.Text },
        //  new TextMessageViewModel{Text="张三消息3",SenderName="张三",Status=MessageStatus.Sent,Type=MessageType.Text }
        //});

        //    keyValuePairs.Add(1, new List<TextMessageViewModel>() {
        //new TextMessageViewModel{Text="李四消息1",SenderName="李四",Status=MessageStatus.Sent,Type=MessageType.Text },
        // new TextMessageViewModel{Text="李四消息2",SenderName="李四",Status=MessageStatus.Sent,Type=MessageType.Text },
        //  new TextMessageViewModel{Text="李四消息3",SenderName="李四",Status=MessageStatus.Sent,Type=MessageType.Text }
        //});

        //    keyValuePairs.Add(2, new List<TextMessageViewModel>() {
        //     new TextMessageViewModel{Text="王五消息1",SenderName="王五",Status=MessageStatus.Sent,Type=MessageType.Text },
        //    new TextMessageViewModel{Text="王五消息2",SenderName="王五",Status=MessageStatus.Sent,Type=MessageType.Text },
        //     new TextMessageViewModel{Text="王五消息3",SenderName="王五",Status=MessageStatus.Sent,Type=MessageType.Text }
        //});
        }


        private Task SwitchConversAsync(long userId)
        {
            //if (chatViewModel != null)
            //{
            //    var messages = keyValuePairs[userId];


            //    chatViewModel.Messages.Clear();
            //    chatViewModel.Messages.AddRange(messages);
            //}
            return Task.CompletedTask;
        }

    }
}
