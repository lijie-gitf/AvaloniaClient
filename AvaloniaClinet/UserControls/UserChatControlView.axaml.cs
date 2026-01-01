using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaClinet.ViewModels;
using DynamicData;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using static System.Collections.Specialized.BitVector32;

namespace AvaloniaClinet;

public partial class UserChatControlView : UserControl
{
    private ListBox _conversationsListBox;

    Dictionary<long, ChatSession> keyValuePairs = new Dictionary<long, ChatSession>();//测试数据
    private ChatControlView _chatControlView;

    private UserChatControlViewModel _userChatControlViewModel;
    private IServiceProvider _serviceProvider;
    public UserChatControlView(IServiceProvider serviceProvider)
    {
        InitializeComponent();
        _serviceProvider= serviceProvider;
        this.AttachedToVisualTree += OnAttachedToVisualTree;
        _chatControlView = this.FindControl<ChatControlView>("ChatControlView");
        List<TextMessageViewModel> msgs = new List<TextMessageViewModel>();
        for (int i = 0; i < 2000; i++)
        {
            msgs.Add(new TextMessageViewModel { Text = $"张三消息{i}", SenderName = "张三", IsSelf = true });
        }
        List<TextMessageViewModel> msgs2 = new List<TextMessageViewModel>();
        for (int i = 0; i < 2000; i++)
        {
            msgs2.Add(new TextMessageViewModel { Text = $"李四消息{i}", SenderName = "李四", IsSelf = true });
        }
        var session1 = new ChatSession() { Title="会话1"};
        session1.Messages.Add(msgs);
        keyValuePairs.Add(0, session1);


        var session2 = new ChatSession() { Title = "会话2" };
        session2.Messages.Add(msgs2);
        keyValuePairs.Add(1, session2);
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
            var chatView = _serviceProvider.GetRequiredService<ChatControlView>();
            var listBox = chatView.listBox;
            _userChatControlViewModel = this.DataContext as UserChatControlViewModel;

            //要切换的会话
            var session = keyValuePairs[selectedItem.UserId];

            //当前的会话
            var currentSession = _userChatControlViewModel.ChatViewModel.CurrentSession;

            //如果当前会话为空，代表第一次进来，无需记录历史状态
            if (currentSession == null)
            {
                if (session.MessageChange == null)
                {
                    session.MessageChange = ScrollToLatestMessage;
                }
                _userChatControlViewModel.ChatViewModel.CurrentSession = session;
                
            }
            else {
                if (currentSession != session)
                {
                
                    //保存历史会话信息
                    SaveHistorySessionState(currentSession, listBox);

                    //跟新到新会话
                    SwitchSessionState(_userChatControlViewModel.ChatViewModel, session,listBox);

  
                }
            }
            
            _userChatControlViewModel.NavigateTo<ChatViewModel>();


        }
    }



    #region 辅助方法

    private void test(int a, int b)
    {
        a = b;
    }
    private void ScrollToLatestMessage()
    {
        var chatView = _serviceProvider.GetRequiredService<ChatControlView>();
        var listBox = chatView.listBox;
        if (listBox?.Items != null && listBox.Items.Count > 0)
        {

            listBox.ScrollIntoView(listBox.Items.Count - 1);
            listBox.ScrollIntoView(listBox.Items.Count - 1);
        }
    }
    /// <summary>
    /// 保存历史会话状态
    /// </summary>
    /// <param name="chatSession"></param>
    /// <param name="listBox"></param>
    private void SaveHistorySessionState(ChatSession chatSession,ListBox listBox)
    {
        if (listBox != null)
        {

            var scrollViewer = listBox.GetScrollViewer();
            if (scrollViewer != null)
            {
                // 判断是否在底部（允许微小误差）
                var isAtBottom = scrollViewer.Extent.Height - scrollViewer.Viewport.Height - scrollViewer.Offset.Y < 50;
                chatSession.IsAtBottom = isAtBottom;

                // 找到第最后一个完全或部分可见的项
                var panel = listBox.ItemsPanelRoot as Panel;

                var item = listBox.GetVirtualItems<ListBoxItem>()?.OrderByDescending(x => x.Bounds.Y).FirstOrDefault();

                if (item.DataContext is MessageViewModel msg)
                {
                    chatSession.FocusedIndex = chatSession.Messages.IndexOf(msg);
                    double top = item.Bounds.Y;
                    double height = item.Bounds.Height;
                    double bottom = top + height;
                    chatSession.RelativeOffset = scrollViewer.Offset.Y;//记录偏移量

                }


            }



        }
    }

    /// <summary>
    /// 更新会话
    /// </summary>
    /// <param name="chatSession"></param>
    /// <param name="listBox"></param>
    private void SwitchSessionState(ChatViewModel chatViewModel, ChatSession chatSession,ListBox listBox)
    {
        chatViewModel.CurrentSession = chatSession;
        if (chatViewModel.CurrentSession.MessageChange == null)
        {
            chatViewModel.CurrentSession.MessageChange = ScrollToLatestMessage;
        }
        var scrollViewer = listBox.FindDescendantOfType<ScrollViewer>();
        if (chatViewModel.CurrentSession.IsAtBottom)
        {
            // 延迟执行以确保UI已更新
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                ScrollToLatestMessage();//跳转到最底部
            }, Avalonia.Threading.DispatcherPriority.Background);
            return;

        }
        if (scrollViewer != null)
        {
            DispatcherTimer.RunOnce(async () =>
            {
                int targetIndex = Math.Clamp(chatViewModel.CurrentSession.FocusedIndex, 0, chatViewModel.CurrentSession.Messages.Count - 1);

                // 第一步：先让目标项进入可视区域
                listBox.ScrollIntoView(targetIndex);

                // 第二步：再次延迟，等待它真正生成
                //await Task.Delay(1);

                scrollViewer.Offset = new Vector(0, chatViewModel.CurrentSession.RelativeOffset);//还原偏移量



            }, TimeSpan.FromMilliseconds(50));


        }
    }
    #endregion
}