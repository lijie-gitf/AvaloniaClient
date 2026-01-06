using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaClinet.ViewModels;
using DynamicData;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace AvaloniaClinet;

public partial class UserChatControlView : UserControl
{
    private ListBox _conversationsListBox;

    Dictionary<long, ChatSession> keyValuePairs = new Dictionary<long, ChatSession>();//测试数据
    private ChatControlView _chatControlView;

    private UserChatControlViewModel _userChatControlViewModel;
    private IServiceProvider _serviceProvider;
    public UserChatControlView()
    {
        InitializeComponent();
        _serviceProvider = App.ServiceProvider;
        this.AttachedToVisualTree += OnAttachedToVisualTree;
        _chatControlView = this.FindControl<ChatControlView>("ChatControlView");
        InitSessionsTestData();
        var chatView = _serviceProvider.GetRequiredService<ChatControlView>();
        var listbox = chatView.listBox;

        listbox.Loaded += (sender, e) =>
        {
            Console.WriteLine("加载数据");
        };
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
                _userChatControlViewModel.ChatViewModel.CurrentSession.IsRecord = true;
                Avalonia.Threading.Dispatcher.UIThread.Post( () =>
                {

                    //scrollViewer.ScrollToEnd();
                    ScrollToLatestMessage();//跳转到最底部
                }, DispatcherPriority.Render);
             
            }
            else
            {
                if (currentSession != session)
                {

                    //保存历史会话信息
                    SaveHistorySessionState(_userChatControlViewModel.ChatViewModel.CurrentSession, listBox);

                    //跟新到新会话
                    SwitchSessionState(_userChatControlViewModel.ChatViewModel, session, listBox);


                }
            }

            _userChatControlViewModel.NavigateTo<ChatViewModel>();


        }
    }



    #region 辅助方法


    /// <summary>
    /// 初始化测试数据
    /// </summary>
    private void InitSessionsTestData()
    {
        var names = new List<string> { "张三", "李四", "王五" };
        Random random = new Random();
        int j = 0;
        foreach (var name in names)
        {

            var currentSession = new ChatSession();
            currentSession.SessionId = Guid.NewGuid().ToString();
            currentSession.Title = name;
            for (int i = 0; i < 500; i++)
            {
                var textMessage = new TextMessageViewModel();

                if (i % 2 > 0)//奇数为别人发的
                {
                    var index = random.Next(0, 3);

                    var snedName = names[index];
                    textMessage.SenderName = snedName;
                    textMessage.IsSelf = false;
                    textMessage.Text = $"{name}你好啊，这是消息{i}1111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111";
                }
                else
                {
                    textMessage.SenderName = name;
                    textMessage.IsSelf = true;
                    textMessage.Text = $"我是{name},消息已收到，这是消息{i}";
                }
                currentSession.Messages.Add(textMessage);

            }
            keyValuePairs.Add(j, currentSession);
            j++;
        }

    }
    private void ScrollToLatestMessage()
    {
        var chatView = _serviceProvider.GetRequiredService<ChatControlView>();
        var listBox = chatView.listBox;
        if (listBox?.Items != null && listBox.Items.Count > 0)
        {
            if (listBox.IsAttachedToVisualTree())
            {
                var scrollViewer = listBox.FindDescendantOfType<ScrollViewer>();
                scrollViewer.ScrollToEnd();
                Dispatcher.UIThread.Invoke(async () =>
                {
                    var items = scrollViewer.GetVirtualItems();
                    MessageViewModel messages = null;
                    messages = items.Select(x => (MessageViewModel)x.DataContext).OrderByDescending(x => x.Timestamp)
                  .FirstOrDefault();//小于一行，找最新一条
                    var nm = ((MessageViewModel)listBox.Items[listBox.Items.Count - 1]);
                    if (messages.Timestamp < ((MessageViewModel)listBox.Items[listBox.Items.Count - 1]).Timestamp)
                    {
                        listBox.ScrollIntoView(listBox.Items.Count - 1);

                        scrollViewer.ScrollToEnd();
                        Console.WriteLine($"二次触发跳转");
                    }

                }, DispatcherPriority.Render);
            
            }
            //var scrollViewer = listBox.FindDescendantOfType<ScrollViewer>();
            //scrollViewer.ScrollToEnd();
            // listBox.ScrollIntoView(listBox.Items.Count - 1);

        }
    }
    /// <summary>
    /// 保存历史会话状态
    /// </summary>
    /// <param name="chatSession"></param>
    /// <param name="listBox"></param>
    private void SaveHistorySessionState(ChatSession chatSession, ListBox listBox)
    {
        if (listBox != null)
        {
            var scrollViewer = listBox.GetScrollViewer();

            if (scrollViewer != null)
            {
                // 判断是否在底部（允许微小误差）
                var isAtBottom = scrollViewer.Extent.Height - scrollViewer.Viewport.Height - scrollViewer.Offset.Y < 50;

                chatSession.IsAtBottom = isAtBottom;
 
                var items = scrollViewer.GetVirtualItems();
                MessageViewModel messages = null;
                if (items.Count > 1)
                {
                    messages = items.Select(x => (MessageViewModel)x.DataContext).OrderByDescending(x => x.Timestamp)
                  .Skip(1).FirstOrDefault();//大于1行，取可视区域的倒数第二行，最新一条可能因为虚拟列表预加载的原因，还原后可能找不到

                }
                else
                {
                    messages = items.Select(x => (MessageViewModel)x.DataContext).OrderByDescending(x => x.Timestamp)
             .FirstOrDefault();//小于一行，找最新一条
                }

                //计算窗口top到可视区域最新一条消息的y便宜量
                var item = items.Where(x => ((MessageViewModel)x.DataContext).Timestamp == messages.Timestamp).FirstOrDefault();

                var transform = item.TransformToVisual(scrollViewer);
                chatSession.RelativeOffset = transform.Value.M32;
                chatSession.RecordTimestamp = messages.Timestamp;//记录可视区域唯最新一条数据的唯一标识

                Console.WriteLine($"保存：{chatSession.RelativeOffset}");
                chatSession.FocusedIndex = chatSession.Messages.IndexOf(messages);

            }



        }
    }

    /// <summary>
    /// 更新会话
    /// </summary>
    /// <param name="chatSession"></param>
    /// <param name="listBox"></param>
    private void SwitchSessionState(ChatViewModel chatViewModel, ChatSession chatSession, ListBox listBox)
    {


        chatViewModel.CurrentSession = chatSession;

        if (chatViewModel.CurrentSession.MessageChange == null)
        {
            chatViewModel.CurrentSession.MessageChange = ScrollToLatestMessage;
        }
        var scrollViewer = listBox.FindDescendantOfType<ScrollViewer>();
        if (chatViewModel.CurrentSession.IsAtBottom || !chatViewModel.CurrentSession.IsRecord)
        {
            // 延迟执行以确保UI已更新
            if (!chatViewModel.CurrentSession.IsRecord)
            {
                chatViewModel.CurrentSession.IsRecord = true;
            }

            Avalonia.Threading.Dispatcher.UIThread.Post(async () =>
            {
    
                //scrollViewer.ScrollToEnd();
               ScrollToLatestMessage();//跳转到最底部
            }, DispatcherPriority.Render);
            return;

        }

        if (scrollViewer != null)
        {
            int targetIndex = Math.Clamp(chatViewModel.CurrentSession.FocusedIndex, 0, chatViewModel.CurrentSession.Messages.Count - 1);


            Dispatcher.UIThread.InvokeAsync(async () =>
            {


                listBox.ScrollIntoView(targetIndex);
                double currentOffset = 0;
                //var items = scrollViewer.GetVirtualItems();//获取滚动条对应的视图树
                var items = listBox.GetVirtualItems<ListBoxItem>();//从listbox的item获取，用滚动条获取可视区域，有时候获取不到，怀疑是布局渲染还没完成导致
                var messsage = items.Select(x => (MessageViewModel)x.DataContext).Where(x => x.Timestamp == chatViewModel.CurrentSession.RecordTimestamp).FirstOrDefault();//获取上次记录在可视区域的最新数据在滚动条视图的信息
                if (messsage != null)
                {
                    var item = items.Where(x => ((MessageViewModel)x.DataContext).Timestamp == messsage.Timestamp).FirstOrDefault();
                    var transform = item.TransformToVisual(scrollViewer);
                    currentOffset = transform.Value.M32;//当前于滚动条y的便宜量
                    double desiredOffset = chatViewModel.CurrentSession.RelativeOffset;//切换会话记录的便宜量
                    double delta = currentOffset - desiredOffset;//改变的偏移量
                    var newOffset = scrollViewer.Offset + new Vector(0, delta);
                    scrollViewer.Offset = newOffset;//调整滚动条位置
                    Console.WriteLine($"恢复：{newOffset.Y}");
                }

                else
                {
                    listBox.ScrollIntoView(targetIndex);
                    Console.WriteLine("为空");
                }
                await Task.CompletedTask;
                //await Dispatcher.UIThread.InvokeAsync(async () =>
                //{

                //}, DispatcherPriority.Render);


            }, DispatcherPriority.Render);


        }
    }

    #endregion
}