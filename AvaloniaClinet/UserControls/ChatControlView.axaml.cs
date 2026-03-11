using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaClinet.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Reactive.Linq;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AvaloniaClinet;

public partial class ChatControlView : UserControl
{
    private IDisposable _dataContextSubscription;
    private ListBox _messagesListBox;

    private ScrollViewer _messageScrollViewer;
    private IDisposable _scrollSubscription;

    public ListBox listBox => MessagesListBox;
    public ChatControlView()
    {
        InitializeComponent();
        listBox.Opacity = 0;
        // 在控件加载完成后获取引用

        this.AttachedToVisualTree += OnAttachedToVisualTree;
        this.DetachedFromVisualTree += OnDetachedFromVisualTree;

    }




    private void SetupSubscriptions()
    {
        // 延迟查找 ScrollViewer
        Dispatcher.UIThread.InvokeAsync(async () =>
        {
            _messageScrollViewer = MessagesListBox.GetVisualDescendants()
                 .OfType<ScrollViewer>()
                 .FirstOrDefault();

            if (_messageScrollViewer != null)
            {
                // 监听滚动
                _scrollSubscription = _messageScrollViewer.GetObservable(ScrollViewer.OffsetProperty)
                    .Throttle(TimeSpan.FromMilliseconds(300))
                    .Where(offset => offset.Y <= 100)//滚动才会触发
                    .Subscribe(_ => LoadHistory())
                 ;
            }
        }, DispatcherPriority.ContextIdle);
    }

    public void LoadHistory()
    {
        Console.WriteLine("查询历史消息");
    }
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        var data = this.DataContext as ChatViewModel;

        Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(async () =>
        {

            if (!data.CurrentSession.IsRecord || data.CurrentSession.IsAtBottom)
            {
                listBox.ScrollIntoView(listBox.ItemCount - 1);
                data.CurrentSession.IsRecord = true;
                if (data.CurrentSession.MessageChange == null)
                {
                    data.CurrentSession.MessageChange = ScrollToLatestMessage;
                }
                else
                {
                    data.CurrentSession.MessageChange -= ScrollToLatestMessage;
                    data.CurrentSession.MessageChange = ScrollToLatestMessage;
                }
            }

            else
            {
                await SwitchSessionState(data);
            }

            if (listBox.Opacity == 0)
            {

                listBox.Opacity = 1;
            }
        }, DispatcherPriority.Render);
        //listBox.LayoutUpdated += (sender, e) =>
        //{
        //    if (!data.CurrentSession.IsRecord || data.CurrentSession.IsAtBottom)
        //    {


        //    }
        //};
    }
    private void ScrollToLatestMessage()
    {


        if (listBox?.Items != null && listBox.Items.Count > 0)
        {


            if (listBox.IsAttachedToVisualTree())
            {
                var scrollViewer = listBox.GetScrollViewer();

                scrollViewer.ScrollToEnd();
                double maxY = Math.Max(0, scrollViewer.Extent.Height - scrollViewer.Viewport.Height) + scrollViewer.Offset.Y;
                scrollViewer.Offset = new Vector(scrollViewer.Offset.X, maxY);//第一次条转到底部，由于虚拟列表可能为完全渲染，导致高度不正确
                Console.WriteLine("滚动111111");
                Avalonia.Threading.Dispatcher.UIThread.Invoke(() =>
                    {
                        listBox.ScrollIntoView(listBox.Items[^1]);

                        var newMaxy = Math.Max(0, scrollViewer.Extent.Height - scrollViewer.Viewport.Height) + scrollViewer.Offset.Y;//第二次获取高度，如果比第一次高，再次进行修正
                        if (newMaxy > maxY)
                        {

                            var items = scrollViewer.GetVirtualItems();

                            scrollViewer.Offset = new Vector(scrollViewer.Offset.X, newMaxy);//第一次条转到底部，由于虚拟列表可能为完全渲染，导致高度不正确

                            //listBox.ScrollIntoView(listBox.Items[^1]);


                        }
                        if (listBox.Opacity == 0)
                        {
                            listBox.Opacity = 1;
                        }



                    }, DispatcherPriority.Render);



            }


        }


    }
    /// <summary>
    /// 更新会话
    /// </summary>
    /// <param name="chatSession"></param>
    /// <param name="listBox"></param>
    private async Task SwitchSessionState(ChatViewModel chatViewModel)
    {



        var scrollViewer = listBox.FindDescendantOfType<ScrollViewer>();

        if (chatViewModel.CurrentSession.MessageChange == null)
        {
            chatViewModel.CurrentSession.MessageChange = ScrollToLatestMessage;
        }
        else
        {
            chatViewModel.CurrentSession.MessageChange -= ScrollToLatestMessage;
            chatViewModel.CurrentSession.MessageChange = ScrollToLatestMessage;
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



        }
    }
    private void OnAttachedToVisualTree(object sender, VisualTreeAttachmentEventArgs e)
    {

        SetupSubscriptions();



        //Avalonia.Threading.Dispatcher.UIThread.Invoke(() =>
        //{

        //    if (!data.CurrentSession.IsRecord || data.CurrentSession.IsAtBottom)
        //    {
        //        listBox.ScrollIntoView(listBox.ItemCount - 1);

        //    }
        //}, DispatcherPriority.Render);

        // 初始滚动到底部
        //ScrollToLatestMessage();

    }

    private void OnDetachedFromVisualTree(object sender, VisualTreeAttachmentEventArgs e)
    {
        // 控件从视觉树分离
        Cleanup();
    }
    private void Cleanup()
    {
        _scrollSubscription?.Dispose();
        _scrollSubscription = null;
        _messageScrollViewer = null;
    }

    protected override void OnUnloaded(RoutedEventArgs e)
    {
        base.OnUnloaded(e);
        this.AttachedToVisualTree -= OnAttachedToVisualTree;
        this.DetachedFromVisualTree -= OnDetachedFromVisualTree;
    }
    private void OnSendClicked(object? sender, MessageSentEventArgs e)
    {
        // 处理发送消息
        Console.WriteLine($"发送消息: {e.Message}");
        Console.WriteLine($"附件数量: {e.Attachments.Count}");

        // 在这里实现发送到服务器的逻辑
        // SendToServer(e.Message, e.Attachments);

        // 可以清空输入框
        if (sender is ChatInputBoxView inputBox)
        {
            // 组件内部已经清空，这里不需要额外操作
            var vm = this.DataContext as ChatViewModel;
            if (vm != null)
            {

                vm.SendMessage();
            }
        }
    }

    private void OnAttachmentAdded(object? sender, AttachmentAddedEventArgs e)
    {
        // 处理附件添加
        Console.WriteLine($"添加附件: {e.Attachment.FileName}");

        // 可以在这里实现上传逻辑
        // UploadAttachment(e.Attachment);
    }
    private void OnAttachmentRemoved(object? sender, AttachmentRemovedEventArgs e)
    {
        Console.WriteLine($"移除附件: {e.AttachmentId}");
    }
    private void MessagesListBox_ActualThemeVariantChanged(object? sender, System.EventArgs e)
    {
    }

    private void OnListBoxScrollChanged(object? sender, ScrollChangedEventArgs e)
    {
        Console.WriteLine($"触发滚动事件:{32131}");
    }
    private void GridSplitter_DragDelta(object? sender, Avalonia.Input.VectorEventArgs e)
    {
        //判断是否在底部
        var scrollViewer = listBox.FindDescendantOfType<ScrollViewer>();

        if (scrollViewer.Extent.Height - scrollViewer.Viewport.Height - scrollViewer.Offset.Y < 20)
        {
            listBox.ScrollIntoView(listBox.ItemCount - 1);
        }

    }
}