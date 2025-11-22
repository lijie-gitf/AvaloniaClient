using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaClinet.ViewModels;
using DynamicData;
using DynamicData.Tests;
using System.Collections.Generic;

namespace AvaloniaClinet;

public partial class UserChatControlView : UserControl
{
    private ListBox _conversationsListBox;

    Dictionary<long, List<TextMessageViewModel>> keyValuePairs = new Dictionary<long, List<TextMessageViewModel>>();//测试数据
    private ChatControlView _chatControlView;

    private UserChatControlViewModel _userChatControlViewModel;
    public UserChatControlView()
    {
        InitializeComponent();
        this.AttachedToVisualTree += OnAttachedToVisualTree;
        _chatControlView = this.FindControl<ChatControlView>("ChatControlView");
        List<TextMessageViewModel> textMessageViewModels = new List<TextMessageViewModel>();
        for (int i = 0; i < 2000; i++)
        {
            textMessageViewModels.Add(new TextMessageViewModel { Text = $"张三消息{i}", SenderName = "张三", Status = MessageStatus.Sent, Type = MessageType.Text });
        }
        keyValuePairs.Add(0,textMessageViewModels);
        //keyValuePairs.Add(0, new List<TextMessageViewModel>() {
        //new TextMessageViewModel{Text="张三消息1",SenderName="张三",Status=MessageStatus.Sent,Type=MessageType.Text },
        // new TextMessageViewModel{Text="张三消息2",SenderName="张三",Status=MessageStatus.Sent,Type=MessageType.Text },
        //  new TextMessageViewModel{Text="张三消息3",SenderName="张三",Status=MessageStatus.Sent,Type=MessageType.Text }
        //});

        keyValuePairs.Add(1, new List<TextMessageViewModel>() {
        new TextMessageViewModel{Text="李四消息1",SenderName="李四",Status=MessageStatus.Sent,Type=MessageType.Text },
         new TextMessageViewModel{Text="李四消息2",SenderName="李四",Status=MessageStatus.Sent,Type=MessageType.Text },
          new TextMessageViewModel{Text="李四消息3",SenderName="李四",Status=MessageStatus.Sent,Type=MessageType.Text }
        });

        keyValuePairs.Add(2, new List<TextMessageViewModel>() {
        new TextMessageViewModel{Text="王五消息1",SenderName="王五",Status=MessageStatus.Sent,Type=MessageType.Text },
         new TextMessageViewModel{Text="王五消息2",SenderName="王五",Status=MessageStatus.Sent,Type=MessageType.Text },
          new TextMessageViewModel{Text="王五消息3",SenderName="王五",Status=MessageStatus.Sent,Type=MessageType.Text }
        });
    }

    private void OnAttachedToVisualTree(object sender, VisualTreeAttachmentEventArgs e)
    {
        // 找到消息列表框
        _conversationsListBox = this.FindControl<ListBox>("ConversationsListBox");

        if (DataContext is ChatViewModel viewModel)
        {
            // 订阅消息集合变化事件，自动滚动到底部
            viewModel.CurrentSession.Messages.CollectionChanged += (s, args) =>
            {
                if (args.NewItems != null && args.NewItems.Count > 0)
                {
                    // 延迟执行以确保UI已更新
                    Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                    {

                    }, Avalonia.Threading.DispatcherPriority.Background);
                }
            };
        }
    }
    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // 获取当前选中的项，这里假设你的数据项是string类型
        var selectedItem = (sender as ListBox)?.SelectedItem as ConversationListViewModel;
        if (selectedItem != null)
        {
            _userChatControlViewModel = this.DataContext as UserChatControlViewModel;
            var messages = keyValuePairs[selectedItem.UserId];

            //_userChatControlViewModel.ChatViewModel.SwitchSessions(messages);
            //_userChatControlViewModel.NavigateTo<ChatViewModel>();

            //var chatViewModel = _chatControlView.DataContext as ChatViewModel;
            //chatViewModel.Messages.Clear();
            //chatViewModel.Messages.AddRange(messages);

        }
    }
}