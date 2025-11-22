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

    Dictionary<long, ChatSession> keyValuePairs = new Dictionary<long, ChatSession>();//测试数据
    private ChatControlView _chatControlView;

    private UserChatControlViewModel _userChatControlViewModel;
    public UserChatControlView()
    {
        InitializeComponent();
        this.AttachedToVisualTree += OnAttachedToVisualTree;
        _chatControlView = this.FindControl<ChatControlView>("ChatControlView");
        List<TextMessageViewModel> msgs = new List<TextMessageViewModel>();
        for (int i = 0;  i < 2000; i++)
        {
            msgs.Add(new TextMessageViewModel { Text = $"张三消息{i}", SenderName = "张三", IsSelf = true });
        }
        List<TextMessageViewModel> msgs2 = new List<TextMessageViewModel>();
        for (int i = 0; i < 2000; i++)
        {
            msgs2.Add(new TextMessageViewModel { Text = $"李四消息{i}", SenderName = "李四", IsSelf = true });
        }
        keyValuePairs.Add(0, new ChatSession
        {
            SessionId="0",
            Title="会话1",
            Messages=new System.Collections.ObjectModel.ObservableCollection<MessageViewModel>
            {
             msgs
            }
        });
        keyValuePairs.Add(1, new ChatSession
        {
            SessionId = "1",
            Title = "会话2",
            Messages = new System.Collections.ObjectModel.ObservableCollection<MessageViewModel>
            {
            msgs2
            }
        });
        keyValuePairs.Add(2, new ChatSession
        {
            SessionId = "2",
            Title = "会话3",
            Messages = new System.Collections.ObjectModel.ObservableCollection<MessageViewModel>
            {
             new TextMessageViewModel{Text="王五消息1",SenderName="王五",IsSelf=true },
             new TextMessageViewModel{Text="王五消息2",SenderName="王五",IsSelf=true },
              new TextMessageViewModel{Text="王五消息3",SenderName="王五",IsSelf=true }
            }
        });
        keyValuePairs.Add(3, new ChatSession
        {
            SessionId = "3",
            Title = "会话4",
            Messages = new System.Collections.ObjectModel.ObservableCollection<MessageViewModel>
            {
             new TextMessageViewModel{Text="赵六消息1",SenderName="赵六",IsSelf=true },
             new TextMessageViewModel{Text="王五消息2",SenderName="赵六",IsSelf=true },
              new TextMessageViewModel{Text="王五消息3",SenderName="赵六",IsSelf=true }
            }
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
           
            _userChatControlViewModel.ChatViewModel.SwitchSession(messages);
            _userChatControlViewModel.NavigateTo<ChatViewModel>();

            //var chatViewModel = _chatControlView.DataContext as ChatViewModel;
            //chatViewModel.Messages.Clear();
            //chatViewModel.Messages.AddRange(messages);

        }
    }
}