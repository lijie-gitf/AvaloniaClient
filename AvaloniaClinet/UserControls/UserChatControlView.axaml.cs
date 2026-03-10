using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaClinet.Common;
using AvaloniaClinet.ViewModels;
using AvaloniaClinet.Views;
using DynamicData;
using Microsoft.Extensions.DependencyInjection;
using Prism.Ioc;
using Prism.Navigation;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace AvaloniaClinet;

public partial class UserChatControlView : UserControl
{


 
    private ChatControlView _chatControlView;

    private UserChatControlViewModel _userChatControlViewModel;
    private IContainerProvider _containerProvider;

    public UserChatControlView()
    {
        InitializeComponent();
        _containerProvider = App.Current.Container;
        this.AttachedToVisualTree += OnAttachedToVisualTree;
        //_chatControlView = this.FindControl<ChatControlView>("ChatControlView");
        //InitSessionsTestData();



    }

    public void SetChatView(Control control)
    {
        _chatControlView = (ChatControlView)control;
    }

    private void OnAttachedToVisualTree(object sender, VisualTreeAttachmentEventArgs e)
    {
        // 找到消息列表框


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

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var data = this.DataContext as UserChatControlViewModel;

        _userChatControlViewModel = this.DataContext as UserChatControlViewModel;
        var selectedItem = (sender as ListBox)?.SelectedItem as ConversationListViewModel;
        if (selectedItem != null)
        {


            //var session = keyValuePairs[selectedItem.UserId];
            if (_userChatControlViewModel.ChatViewModel.CurrentSession == null)
            {
                _userChatControlViewModel.ChatViewModel.CurrentSession = selectedItem.ChatSession;
            }
            else
            {
                var listBox = _chatControlView.listBox;
                if (_userChatControlViewModel.ChatViewModel.CurrentSession.Messages != null && _userChatControlViewModel.ChatViewModel.CurrentSession.Messages.Count > 0)
                {
                    SaveHistorySessionState(_userChatControlViewModel.ChatViewModel.CurrentSession, listBox);
                }

                _userChatControlViewModel.ChatViewModel.CurrentSession = selectedItem.ChatSession;
            }
            if (selectedItem.ChatSession.Messages == null)
            {
                var messages= await _userChatControlViewModel.GetChatMessagesAsync(selectedItem.ConversationId);
                selectedItem.ChatSession.Messages =new System.Collections.ObjectModel.ObservableCollection<MessageViewModel> { messages };
            }
            if (data.CurrentPage != null)
            {

                data.CurrentPage = null;
            }
            if (_chatControlView != null)
            {

                _chatControlView = null;
            }

            _userChatControlViewModel.NavigateTo<ChatViewModel>();
        }
    }
    //private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    //{


    //    // 获取当前选中的项，这里假设你的数据项是string类型


    //    var selectedItem = (sender as ListBox)?.SelectedItem as ConversationListViewModel;
    //    if (selectedItem != null)
    //    {
    //        _userChatControlViewModel = this.DataContext as UserChatControlViewModel;
    //        var chatView = _serviceProvider.GetRequiredService<ChatControlView>();
    //        var listBox = chatView.listBox;
    //        listBox.Opacity = 0;


    //        //要切换的会话
    //        var session = keyValuePairs[selectedItem.UserId];

    //        //当前的会话
    //        var currentSession = _userChatControlViewModel.ChatViewModel.CurrentSession;

    //        //如果当前会话为空，代表第一次进来，无需记录历史状态
    //        if (currentSession == null)
    //        {
    //            _userChatControlViewModel.NavigateTo<ChatViewModel>();
    //            if (session.MessageChange == null)
    //            {
    //                session.MessageChange = ScrollToLatestMessage;
    //            }

    //            _userChatControlViewModel.ChatViewModel.CurrentSession = session;
    //            _userChatControlViewModel.ChatViewModel.CurrentSession.IsRecord = true;

    //            ScrollToLatestMessage();//跳转到最底部

    //        }
    //        else
    //        {
    //            if (currentSession != session)
    //            {

    //                //保存历史会话信息
    //                SaveHistorySessionState(_userChatControlViewModel.ChatViewModel.CurrentSession, listBox);

    //                //跟新到新会话
    //               await SwitchSessionState(_userChatControlViewModel.ChatViewModel, session, listBox);


    //            }
    //        }



    //    }
    //}

    /// <summary>
    /// 分割线开始拖动
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void GridSplitter_DragStarted(object? sender, Avalonia.Input.VectorEventArgs e)
    {
       
         Console.WriteLine(leftBorder.Bounds.Width);
    }

    /// <summary>
    /// 分割线拖动中
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void GridSplitter_DragDelta(object? sender, Avalonia.Input.VectorEventArgs e)
    {
        //var splitter = sender as GridSplitter;
        //var grid = splitter?.Parent as Grid;
        //if (grid == null) return;

        //int colIndex = Grid.GetColumn(splitter) - 1;
        //if (colIndex < 0) return;
        //var col = grid.ColumnDefinitions[colIndex];

        //if (col.Width.Value >= col.MaxWidth)
        //{
        //    col.Width = new GridLength(col.MaxWidth);
        //}
        //else if (col.Width.Value <= col.MinWidth)
        //{
        //    col.Width = new GridLength(col.MinWidth);
        //}
        //Console.WriteLine(col.Width);
    }

    /// <summary>
    /// 分割线拖动完成
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void GridSplitter_DragCompleted(object? sender, Avalonia.Input.VectorEventArgs e)
    {

    }
    #region 辅助方法


    /// <summary>
    /// 初始化测试数据
    /// </summary>
    //private void InitSessionsTestData()
    //{
    //    var names = new List<string> { "张三", "李四", "王五" };
    //    Random random = new Random();
    //    int j = 0;
    //    foreach (var name in names)
    //    {

    //        var currentSession = new ChatSession();
    //        currentSession.SessionId = Guid.NewGuid().ToString();
    //        currentSession.Title = name;
    //        for (int i = 0; i < 10000; i++)
    //        {
    //            var textMessage = new TextMessageViewModel();

    //            if (i % 2 > 0)//奇数为别人发的
    //            {
    //                var index = random.Next(0, 3);

    //                var snedName = names[index];
    //                textMessage.SenderName = snedName;
    //                textMessage.IsSelf = false;
    //                textMessage.Text = $"{name}你好啊，这是消息{i}1111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111";
    //            }
    //            else
    //            {
    //                textMessage.SenderName = name;
    //                textMessage.IsSelf = true;
    //                textMessage.Text = $"我是{name},消息已收到，这是消息{i}";
    //            }
    //            currentSession.Messages.Add(textMessage);

    //        }
    //        keyValuePairs.Add(j, currentSession);
    //        j++;
    //    }

    //}
    private void ScrollToLatestMessage()
    {
        Avalonia.Threading.Dispatcher.UIThread.Post(async () =>
        {
            var chatView = _containerProvider.Resolve<ChatControlView>();
            var listBox = chatView.listBox;
            if (listBox?.Items != null && listBox.Items.Count > 0)
            {


                if (listBox.IsAttachedToVisualTree())
                {
                    var scrollViewer = listBox.GetScrollViewer();


                    double maxY = Math.Max(0, scrollViewer.Extent.Height - scrollViewer.Viewport.Height) + scrollViewer.Offset.Y;
                    scrollViewer.Offset = new Vector(scrollViewer.Offset.X, maxY);//第一次条转到底部，由于虚拟列表可能为完全渲染，导致高度不正确

                    Avalonia.Threading.Dispatcher.UIThread.Post(async () =>
                    {


                        var newMaxy = Math.Max(0, scrollViewer.Extent.Height - scrollViewer.Viewport.Height) + scrollViewer.Offset.Y;//第二次获取高度，如果比第一次高，再次进行修正
                        if (newMaxy > maxY)
                        {

                            //var items = scrollViewer.GetVirtualItems();

                            scrollViewer.Offset = new Vector(scrollViewer.Offset.X, newMaxy);//第一次条转到底部，由于虚拟列表可能为完全渲染，导致高度不正确

                            //listBox.ScrollIntoView(listBox.Items[^1]);


                        }
                        if (listBox.Opacity == 0)
                        {
                            listBox.Opacity = 1;
                        }
                        await Task.CompletedTask;


                    }, DispatcherPriority.ContextIdle);

                    await Task.CompletedTask;

                }


            }
        });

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

                //var items = scrollViewer.GetVirtualItems();
                var items = listBox.GetVirtualItems<ListBoxItem>();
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
    private async Task SwitchSessionState(ChatViewModel chatViewModel, ChatSession chatSession, ListBox listBox)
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
            //      listBox.Opacity = 0;

            ScrollToLatestMessage();//跳转到最底部
            return;

        }

        if (scrollViewer != null)
        {
            int targetIndex = Math.Clamp(chatViewModel.CurrentSession.FocusedIndex, 0, chatViewModel.CurrentSession.Messages.Count - 1);
            var targetMessage = chatViewModel.CurrentSession.Messages[targetIndex];

            // === 关键：等待 UI 完全更新后再操作 ===
            await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Render);
            // 先滚动到目标项（这是最可靠的起点）
            listBox.ScrollIntoView(targetIndex);
            listBox.Opacity = 1;

            // 等待滚动和布局真正稳定（Avalonia 缺少 ScrollCompleted，用小延迟+Render兜底）
            //    //await Task.Delay(10);
            await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Render);

            // 现在安全读取可视项
            var visibleItems = listBox.GetVirtualItems<ListBoxItem>();
            var recordTimestamp = chatViewModel.CurrentSession.RecordTimestamp;
            var targetItem = visibleItems
        .FirstOrDefault(x => ((MessageViewModel)x.DataContext).Timestamp == recordTimestamp);

            if (targetItem != null)
            {
                try
                {
                    var transform = targetItem.TransformToVisual(scrollViewer);
                    double currentOffset = transform.Value.M32;
                    double desiredOffset = chatViewModel.CurrentSession.RelativeOffset;
                    //double delta = desiredOffset - currentOffset; // 注意：目标 - 当前
                    double delta = currentOffset - desiredOffset;//改变的偏移量
                    var newOffsetY = scrollViewer.Offset.Y + delta;

                    // 边界检查：防止滚动出界
                    double maxOffsetY = Math.Max(0, scrollViewer.Extent.Height - scrollViewer.Viewport.Height);
                    newOffsetY = Math.Clamp(newOffsetY, 0, maxOffsetY);

                    // 只设置一次！
                    scrollViewer.Offset = new Vector(scrollViewer.Offset.X, newOffsetY);
                    Console.WriteLine($"[ScrollRestore] 成功恢复到: {newOffsetY}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ScrollRestore] 错误: {ex.Message}");
                    // 出错时保持 ScrollIntoView 的结果，不卡死
                }
            }
            else
            {
                // 如果目标不在可视区，就信任 ScrollIntoView 的结果，不再重试！
                Console.WriteLine("[ScrollRestore] 目标项不在可视区域，放弃微调");
            }
            //Dispatcher.UIThread.InvokeAsync(async () =>
            //{

            //    listBox.ScrollIntoView(targetIndex);
            //    if (listBox.Opacity == 0)
            //    {
            //        listBox.Opacity = 1;
            //    }
            //    double currentOffset = 0;
            //    //var items = scrollViewer.GetVirtualItems();//获取滚动条对应的视图树

            //    // 2. 等待布局稳定
            //    await Dispatcher.UIThread.InvokeAsync(async () =>
            //    {
            //        var items = listBox.GetVirtualItems<ListBoxItem>();//从listbox的item获取，用滚动条获取可视区域，有时候获取不到，怀疑是布局渲染还没完成导致
            //        var messsage = items.Select(x => (MessageViewModel)x.DataContext).Where(x => x.Timestamp == chatViewModel.CurrentSession.RecordTimestamp).FirstOrDefault();//获取上次记录在可视区域的最新数据在滚动条视图的信息
            //        if (messsage != null)
            //        {
            //            var item = items.Where(x => ((MessageViewModel)x.DataContext).Timestamp == messsage.Timestamp).FirstOrDefault();
            //            var transform = item.TransformToVisual(scrollViewer);
            //            currentOffset = transform.Value.M32;//当前于滚动条y的便宜量
            //            double desiredOffset = chatViewModel.CurrentSession.RelativeOffset;//切换会话记录的便宜量
            //            double delta = currentOffset - desiredOffset;//改变的偏移量
            //            var newOffset = scrollViewer.Offset + new Vector(0, delta);
            //            scrollViewer.Offset = newOffset;//调整滚动条位置
            //            Console.WriteLine($"恢复：{newOffset.Y}");
            //        }

            //        else
            //        {
            //            listBox.ScrollIntoView(targetIndex);
            //            Console.WriteLine("为空");
            //        }
            //        if (listBox.Opacity == 0)
            //        {
            //            listBox.Opacity = 1;
            //        }
            //    }, DispatcherPriority.ContextIdle);


            //}, DispatcherPriority.ContextIdle);


        }
    }

    private void AddFriend_Click(object? sender, RoutedEventArgs e)
    {
        var manW = App.Current.Container.Resolve<MainWindow>();
        var regio1n = RegionManager.GetRegionManager(manW);
        if (!WindowHelper.OpenOrActivate<SearchFriendsView>(App.Current.Container))
        {
            var window = App.Current.Container.Resolve<CommonPopupWindow>();
            window.Width = 250;
            window.Height = 350;
            window.Show();
            window.Loaded += (s, e) =>
            {

                RegionManager.UpdateRegions();

                var region = RegionManager.GetRegionManager(window);

                region.RequestNavigate(RegionNames.PopupRegion, nameof(SearchFriendsView), (x) =>
                {

                }, new NavigationParameters { { "pwin", window } });
            };
        }


    }

    private void AddFriend_Click1(object? sender, RoutedEventArgs e)
    {
        var window = App.Current.Container.Resolve<CommonPopupWindow>();
        window.Width = 250;
        window.Height = 550;
        window.Show();
        window.Loaded += (s, e) =>
        {

            RegionManager.UpdateRegions();
            var region = RegionManager.GetRegionManager(window);
            window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            region.RequestNavigate(RegionNames.PopupRegion, nameof(UserRegisterView));
        };
    }



    #endregion
}