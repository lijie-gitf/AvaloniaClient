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
                Dispatcher.UIThread.Post(() =>
                {
                    ScrollToLatestMessage();//跳转到最底部
                });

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

            listBox.ScrollIntoView(listBox.Items.Count - 1);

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

                // 找到第最后一个完全或部分可见的项
                //var panel = listBox.ItemsPanelRoot as Panel;

                //var item = listBox.GetSelfAndVisualDescendants().Where(x => x.GetType() == typeof(ListBoxItem)).OrderByDescending(x => (x as ListBoxItem).Bounds.Y).FirstOrDefault();
                //var items = listBox.GetVirtualItems<ListBoxItem>();

                //var item = items?.OrderByDescending(x => x.Bounds.Y).FirstOrDefault();
                //var items = scrollViewer.GetVirtualItems<MessageViewModel>();
                //var item = items.OrderByDescending(x => x.Timestamp).FirstOrDefault();
                var items = scrollViewer.GetVirtualItems();
                MessageViewModel messages = null;
                if (items.Count > 1)
                {
                    messages = items.Select(x => (MessageViewModel)x.DataContext).OrderByDescending(x => x.Timestamp)
                  .Skip(1).FirstOrDefault();

                }
                else
                {
                    messages = items.Select(x => (MessageViewModel)x.DataContext).OrderByDescending(x => x.Timestamp)
             .FirstOrDefault();
                }


                //var isFullyVisible = false;
                //ContentPresenter lastIitem = null;
                //foreach (var item in items)
                //{
                //    if (((MessageViewModel)item.DataContext).Timestamp == models.Timestamp)
                //    {
                //        var transform = item.TransformToVisual(scrollViewer);
                //        lastIitem = item;
                //        double itemTop = transform.Value.M32;
                //        double itemBottom = itemTop + item.Bounds.Height;
                //        // ScrollViewer 视口范围（在内容坐标系中）
                //        double viewportTop = scrollViewer.Offset.Y;
                //        double viewportBottom = viewportTop + scrollViewer.Viewport.Height;
                //        // 判断：消息顶部 >= 视口顶部 && 消息底部 <= 视口底部
                //        isFullyVisible = (itemTop >= viewportTop) && (itemBottom <= viewportBottom);

                //        break;

                //    }
                //}
                //if (!isFullyVisible)
                //{
                //    items.Remove(lastIitem);
                //    models = items.Select(x => (MessageViewModel)x.DataContext).OrderByDescending(x => x.Timestamp)
                //       .FirstOrDefault();
                //}
                foreach (var item in items)
                {
                    if (((MessageViewModel)item.DataContext).Timestamp == messages.Timestamp)
                    {
                        var transform = item.TransformToVisual(scrollViewer);

                        chatSession.RelativeOffset = transform.Value.M32;
                        Console.WriteLine($"保存：{chatSession.RelativeOffset}");
                        chatSession.RecordTimestamp = messages.Timestamp;


                    }
                }
                chatSession.FocusedIndex = chatSession.Messages.IndexOf(messages);


                //chatSession.RelativeOffset = scrollViewer.Offset.Y;//记录偏移量


                // 获取当前可视区域最底部附近的项（或最后一个完全可见项）

                //if (item.DataContext is MessageViewModel msg)
                //{

                //    chatSession.FocusedIndex = chatSession.Messages.IndexOf(msg);
                //    double top = item.Bounds.Y;
                //    double height = item.Bounds.Height;
                //    double bottom = top + height;
                //    chatSession.RelativeOffset = scrollViewer.Offset.Y;//记录偏移量

                //}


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

            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {

                ScrollToLatestMessage();//跳转到最底部
            }, DispatcherPriority.Render);
            return;

        }

        if (scrollViewer != null)
        {
            int targetIndex = Math.Clamp(chatViewModel.CurrentSession.FocusedIndex, 0, chatViewModel.CurrentSession.Messages.Count - 1);

            //scrollViewer.Offset = new Vector(0, chatViewModel.CurrentSession.RelativeOffset);//还原偏移量
            Dispatcher.UIThread.InvokeAsync(async () =>
            {


                listBox.ScrollIntoView(targetIndex);
                #region


                #endregion
                double offy = 0;
                var items = scrollViewer.GetVirtualItems();
                //var container = listBox.ItemContainerGenerator.ContainerFromIndex(targetIndex) as Control;



                var models = items.Select(x => (MessageViewModel)x.DataContext).Where(x => x.Timestamp == chatViewModel.CurrentSession.RecordTimestamp).FirstOrDefault();
                if (models != null)
                {
                    foreach (var item in items)
                    {
                        if (((MessageViewModel)item.DataContext).Timestamp == models.Timestamp)
                        {
                            var transform = item.TransformToVisual(scrollViewer);
                            offy = transform.Value.M32;
                            Console.WriteLine($"恢复：{offy}");

                        }
                    }
                    double currentOffset = offy;
                    double desiredOffset = chatViewModel.CurrentSession.RelativeOffset;
                    double delta = currentOffset - desiredOffset;
                    var newOffset = scrollViewer.Offset + new Vector(0, delta);

                    scrollViewer.Offset = newOffset;
                }
                else
                {
                    listBox.ScrollIntoView(targetIndex);
                    Console.WriteLine("为空");
                }
                await Task.CompletedTask;

            }, DispatcherPriority.Render);


            //_ =DispatcherTimer.RunOnce(async () =>
            //{

            //    //scrollViewer.Offset = new Vector(0, chatViewModel.CurrentSession.RelativeOffset);//还原偏移量

            //    //Dispatcher.UIThread.Post(async () => {

            //    //    int targetIndex = Math.Clamp(chatViewModel.CurrentSession.FocusedIndex, 0, chatViewModel.CurrentSession.Messages.Count - 1);
            //    //    // 保存当前偏移量
            //    //    var currentOffset = scrollViewer.Offset;
            //    //    // 第一步：先让目标项进入可视区域
            //    //    listBox.ScrollIntoView(targetIndex);
            //    //    // 等待布局完成
            //    //    await WaitForLayout(listBox);

            //    //    // 获取 ScrollIntoView 后的新偏移量
            //    //    var newOffset = scrollViewer.Offset;

            //    //    // 第二步：再次延迟，等待它真正生成
            //    //    //await Task.Delay(10);
            //    //    // 计算并应用恢复偏移量
            //    //    var restoreOffset = new Vector(
            //    //        0,
            //    //        chatViewModel.CurrentSession.RelativeOffset + (newOffset.Y - currentOffset.Y)
            //    //    );
            //    //    scrollViewer.Offset = restoreOffset;//还原偏移量

            //    //}, DispatcherPriority.Render);


            //}, TimeSpan.FromMilliseconds(50));


        }
    }
    private async Task WaitForLayout(ListBox listBox)
    {
        // 方法1：等待特定延迟（简单但可能不稳定）
        await Task.Delay(50);

        // 方法2：等待布局完成事件
        var tcs = new TaskCompletionSource<bool>();
        EventHandler? handler = null;

        handler = (s, e) =>
        {
            listBox.LayoutUpdated -= handler;
            tcs.SetResult(true);
        };

        listBox.LayoutUpdated += handler;
        await tcs.Task;

        // 额外小延迟确保稳定
        await Task.Delay(10);
    }
    #endregion
}