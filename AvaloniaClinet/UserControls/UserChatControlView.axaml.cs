using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaClinet.ViewModels;
using DynamicData;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;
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

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {


        // 获取当前选中的项，这里假设你的数据项是string类型
       
        var selectedItem = (sender as ListBox)?.SelectedItem as ConversationListViewModel;
        if (selectedItem != null)
        {
            var chatView = _serviceProvider.GetRequiredService<ChatControlView>();
            var listBox = chatView.listBox;
            listBox.Opacity = 0;
            _userChatControlViewModel = this.DataContext as UserChatControlViewModel;

            //要切换的会话
            var session = keyValuePairs[selectedItem.UserId];

            //当前的会话
            var currentSession = _userChatControlViewModel.ChatViewModel.CurrentSession;

            //如果当前会话为空，代表第一次进来，无需记录历史状态
            if (currentSession == null)
            {


    
   
                await Dispatcher.UIThread.InvokeAsync(() =>
                {
                    _userChatControlViewModel.ChatViewModel.CurrentSession = new ChatSession();
                    _userChatControlViewModel.ChatViewModel.CurrentSession.IsRecord = true;
                    _userChatControlViewModel.ChatViewModel.CurrentSession.Title = session.Title;
                    _userChatControlViewModel.ChatViewModel.CurrentSession.Messages.Clear();
                    _userChatControlViewModel.ChatViewModel.CurrentSession.Messages.AddRange(session.Messages);
                    if (_userChatControlViewModel.ChatViewModel.CurrentSession.MessageChange == null)
                    {
                        _userChatControlViewModel.ChatViewModel.CurrentSession.MessageChange = ScrollToLatestMessage;
                    }
                });
               

                ScrollToLatestMessage();//跳转到最底部

            }
            else
            {
                if (currentSession != session)
                {

                    //保存历史会话信息
                    SaveHistorySessionState(_userChatControlViewModel.ChatViewModel.CurrentSession, listBox, selectedItem.UserId);

                    //跟新到新会话
                    await SwitchSessionState(_userChatControlViewModel.ChatViewModel, session, listBox);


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
            for (int i = 0; i < 10000; i++)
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
        Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(async () =>
        {
            var chatView = _serviceProvider.GetRequiredService<ChatControlView>();
            var listBox = chatView.listBox;
            if (listBox?.Items != null && listBox.Items.Count > 0)
            {


                if (listBox.IsAttachedToVisualTree())
                {
                    var scrollViewer = listBox.GetScrollViewer();


                    double maxY = Math.Max(0, scrollViewer.Extent.Height - scrollViewer.Viewport.Height) + scrollViewer.Offset.Y;
                    scrollViewer.Offset = new Vector(scrollViewer.Offset.X, maxY);//第一次条转到底部，由于虚拟列表可能为完全渲染，导致高度不正确

                   await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(async () =>
                    {


                        var newMaxy = Math.Max(0, scrollViewer.Extent.Height - scrollViewer.Viewport.Height) + scrollViewer.Offset.Y;//第二次获取高度，如果比第一次高，再次进行修正
                        if (newMaxy > maxY)
                        {

                            //var items = scrollViewer.GetVirtualItems();

                            //scrollViewer.Offset = new Vector(scrollViewer.Offset.X, newMaxy);//第一次条转到底部，由于虚拟列表可能为完全渲染，导致高度不正确

                            listBox.ScrollIntoView(listBox.Items.Count-1);


                        }
                        if (listBox.Opacity == 0)
                        {
                            listBox.Opacity = 1;
                        }



                    }, DispatcherPriority.ContextIdle);



                }


            }
        });
      
    }
    /// <summary>
    /// 保存历史会话状态
    /// </summary>
    /// <param name="chatSession"></param>
    /// <param name="listBox"></param>
    private void SaveHistorySessionState(ChatSession chatSession, ListBox listBox,long userId)
    {
        if (listBox != null)
        {
            var userSession = keyValuePairs[userId];
            var scrollViewer = listBox.GetScrollViewer();

            if (scrollViewer != null)
            {
                // 判断是否在底部（允许微小误差）
                var isAtBottom = scrollViewer.Extent.Height - scrollViewer.Viewport.Height - scrollViewer.Offset.Y < 50;

                userSession.IsAtBottom = isAtBottom;

                var items = scrollViewer.GetVirtualItems();
                //var items= listBox.GetVirtualItems<ListBoxItem>();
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
                userSession.RelativeOffset = transform.Value.M32;
                userSession.RecordTimestamp = messages.Timestamp;//记录可视区域唯最新一条数据的唯一标识

                Console.WriteLine($"保存：{chatSession.RelativeOffset}");
                userSession.FocusedIndex = chatSession.Messages.IndexOf(messages);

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
        if (_userChatControlViewModel.ChatViewModel.CurrentSession.MessageChange != null)
        {
            _userChatControlViewModel.ChatViewModel.CurrentSession.MessageChange -= ScrollToLatestMessage;
        }


        //await Dispatcher.UIThread.InvokeAsync(() =>
        //{
           
        //});
        //listBox.ItemsSource = null;
        _userChatControlViewModel.ChatViewModel.CurrentSession.IsRecord = chatSession.IsRecord;
        _userChatControlViewModel.ChatViewModel.CurrentSession.Title = chatSession.Title;
        _userChatControlViewModel.ChatViewModel.CurrentSession.RecordTimestamp = chatSession.RecordTimestamp;
        _userChatControlViewModel.ChatViewModel.CurrentSession.RelativeOffset = chatSession.RelativeOffset;
        _userChatControlViewModel.ChatViewModel.CurrentSession.Messages.Clear();
        // listBox.ItemsSource = chatSession.Messages;
        _userChatControlViewModel.ChatViewModel.CurrentSession.Messages.AddRange(chatSession.Messages);

        _userChatControlViewModel.ChatViewModel.CurrentSession.MessageChange = ScrollToLatestMessage;

        if (_userChatControlViewModel.ChatViewModel.CurrentSession.IsAtBottom || !_userChatControlViewModel.ChatViewModel.CurrentSession.IsRecord)
        {
            // 延迟执行以确保UI已更新
            if (!_userChatControlViewModel.ChatViewModel.CurrentSession.IsRecord)
            {
                chatSession.IsRecord= true;
                _userChatControlViewModel.ChatViewModel.CurrentSession.IsRecord = true;
            }
            //      listBox.Opacity = 0;

            ScrollToLatestMessage();//跳转到最底部
            return;

        }

        //chatViewModel.CurrentSession = chatSession;

        //listBox.ItemsSource = chatSession.Messages;



        var scrollViewer = listBox.FindDescendantOfType<ScrollViewer>();
        if (scrollViewer != null)
        {
            int targetIndex = Math.Clamp(_userChatControlViewModel.ChatViewModel.CurrentSession.FocusedIndex, 0, chatViewModel.CurrentSession.Messages.Count - 1);
            //var targetMessage = chatViewModel.CurrentSession.Messages[targetIndex];

           await Dispatcher.UIThread.InvokeAsync(async () =>
            {
                if (listBox.Items[targetIndex] == null)
                {
                    return;
                }

                listBox.ScrollIntoView(targetIndex);
                double currentOffset = 0;
                //var items = scrollViewer.GetVirtualItems();//获取滚动条对应的视图树

                // 2. 等待布局稳定
                await Dispatcher.UIThread.InvokeAsync(async () => {

                    var items = listBox.GetVirtualItems<ListBoxItem>();//从listbox的item获取，用滚动条获取可视区域，有时候获取不到，怀疑是布局渲染还没完成导致
                    var messsage = items.Select(x => (MessageViewModel)x.DataContext).Where(x => x.Timestamp == _userChatControlViewModel.ChatViewModel.CurrentSession.RecordTimestamp).FirstOrDefault();//获取上次记录在可视区域的最新数据在滚动条视图的信息
                    if (messsage != null)
                    {
                        var item = items.Where(x => ((MessageViewModel)x.DataContext).Timestamp == messsage.Timestamp).FirstOrDefault();
                        var transform = item.TransformToVisual(scrollViewer);
                        currentOffset = transform.Value.M32;//当前于滚动条y的便宜量
                        double desiredOffset = _userChatControlViewModel.ChatViewModel.CurrentSession.RelativeOffset;//切换会话记录的便宜量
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
                    if (listBox.Opacity == 0)
                    {
                        listBox.Opacity = 1;
                    }
                }, DispatcherPriority.ContextIdle);


           
            }, DispatcherPriority.ContextIdle);


        }
    }

    #endregion
}