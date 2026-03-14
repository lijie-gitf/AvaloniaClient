using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.Utilities;
using Avalonia.VisualTree;
using AvaloniaClinet.ViewModels;
using DotNetty.Common.Concurrency;
using IM.Application.Events;
using IM.Core.Events;
using Microsoft.Extensions.DependencyInjection;
using NetTaste;
using Prism.Events;
using Prism.Ioc;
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
    IDisposable scrollToLatestToken = null;

    public ChatControlView()
    {
        InitializeComponent();
        MessagesListBox.Opacity = 0;
        // 在控件加载完成后获取引用

        var eventAggregator = App.Current.Container.Resolve<IEventAggregator>();
       
        scrollToLatestToken = eventAggregator.GetEvent<UiEvent<SendMessageAfterEventArgs>>().Subscribe(e => {

            ScrollToLatestMessage();
        });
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
                ScrollToLatestMessage();
                //listBox.ScrollIntoView(listBox.ItemCount - 1);

                data.CurrentSession.IsRecord = true;
               
            }

            else
            {
                //await SwitchSessionState(data);
                await RestorePositionAsync(MessagesListBox);
            }

            if (MessagesListBox.Opacity == 0)
            {

                MessagesListBox.Opacity = 1;
            }
        }, DispatcherPriority.Render);
    
    }

    private void SaveViewportState(ListBox listBox)
    {

        var scrollViewer = listBox.FindDescendantOfType<ScrollViewer>();
        var virtualizingPanel = listBox.FindDescendantOfType<VirtualizingStackPanel>();
        if (scrollViewer == null || virtualizingPanel == null) return;
        // 获取真实可视的容器
        var trueVisibleContainers =listBox.GetTrueVisibleContainers();
        if (!trueVisibleContainers.Any()) return;

        // 取中间位置的容器作为锚点
        //var anchorContainer = trueVisibleContainers[trueVisibleContainers.Count / 2];
        var anchorContainer = trueVisibleContainers.LastOrDefault();
        var anchorItem = anchorContainer.DataContext;
      
           
        // 获取该容器的索引（用于验证）
        var anchorIndex = listBox.IndexFromContainer(anchorContainer);
        
        // 获取面板的已实现范围
        int firstRealized = virtualizingPanel.FirstRealizedIndex;
        int lastRealized = virtualizingPanel.LastRealizedIndex;

        // 记录锚点信息时，同时记录索引和它在已实现范围中的相对位置
        double relativePositionInRealizedRange =
            (double)(anchorIndex - firstRealized) / (lastRealized - firstRealized);

        // 计算锚点距离视口顶部的精确偏移
        var anchorBounds = anchorContainer.Bounds
            .TransformToAABB(anchorContainer.TransformToVisual(listBox)!.Value);
        var offsetFromViewportTop = scrollViewer.Offset.Y;
        if (this.DataContext is ChatViewModel model)
        {
            if (model.CurrentSession.ConversationId == "single_2032767019497164800_2032767051239657472")
            {
                Console.WriteLine($"最后的值：{((TextMessageViewModel)anchorItem)?.Text}");
            }
            model.CurrentSession.AnchorItem = anchorItem;
            model.CurrentSession.FocusedIndex = anchorIndex;
            model.CurrentSession.RelativeOffset = offsetFromViewportTop;
            model.CurrentSession.RelativePositionInCache = relativePositionInRealizedRange;
            model.CurrentSession.ViewportHeight = scrollViewer.Viewport.Height;
            var isAtBottom = scrollViewer.Extent.Height - scrollViewer.Viewport.Height - scrollViewer.Offset.Y <= 50;
            model.CurrentSession.IsAtBottom = isAtBottom;
            if (model.CurrentSession.ConversationId == "single_2032767019497164800_2032767051239657472")
            {
                Console.WriteLine($"保存索引位置:{anchorIndex}");
                Console.WriteLine($"保存偏移:{model.CurrentSession.RelativeOffset}");
            }
           
        }
    }
    private async Task AdjustToExactPosition(ListBox listBox, Control container, double targetOffset)
    {
        var scrollViewer = listBox.FindDescendantOfType<ScrollViewer>();
        if (scrollViewer == null) return;

        // 需要等待布局稳定
        await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Render);

        var bounds = container.Bounds.TransformToAABB(
            container.TransformToVisual(listBox)!.Value);

        // 计算需要滚动到的目标位置


        // 计算需要滚动到的目标位置
        //var targetVerticalOffset = bounds.Top - targetOffset;
        var targetVerticalOffset = targetOffset;

        // 确保不超出边界
        targetVerticalOffset = Math.Max(0, Math.Min(
            targetVerticalOffset,
            scrollViewer.Extent.Height - scrollViewer.Viewport.Height
        ));
        var model = this.DataContext as ChatViewModel;
        if (model.CurrentSession.ConversationId == "single_2032767019497164800_2032767051239657472")
        {
            Console.WriteLine($"缓存偏移量：{targetVerticalOffset},目前偏移量{scrollViewer.Offset.Y}");
        }


        //scrollViewer.Offset = new Vector(scrollViewer.Offset.X, newOffsetY);
    }

 
    public async Task RestorePositionAsync(ListBox listBox)
    {
        if (this.DataContext is ChatViewModel model)
        {
            if (model.CurrentSession.ConversationId == "single_2032767019497164800_2032767051239657472")
            {
                Console.WriteLine($"加载时索引位置:{model.CurrentSession.FocusedIndex}");
                Console.WriteLine($"加载时偏移:{model.CurrentSession.RelativeOffset}");
            }

            // 策略1：先尝试直接通过数据项定位（最精确）
            var anchorContainer = listBox.ContainerFromItem(model.CurrentSession.AnchorItem);

            if (anchorContainer != null)
            {
                // 成功找到容器，直接微调位置
                await AdjustToExactPosition(listBox, anchorContainer, model.CurrentSession.RelativeOffset);
                return;
            }

            // 策略2：通过索引定位（需要数据支持索引）
            if (model.CurrentSession.FocusedIndex >= 0)
            {
                // 先滚动到该索引附近
                listBox.ScrollIntoView(model.CurrentSession.FocusedIndex);

                // 等待一帧让UI更新
                await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Render);

                // 再次尝试获取容器
                anchorContainer = listBox.ContainerFromIndex(model.CurrentSession.FocusedIndex);

                if (anchorContainer != null)
                {
                    

                  



                    // 如果面板的缓存范围包含了这个索引，应该能拿到容器
                    await AdjustToExactPosition(listBox, anchorContainer, model.CurrentSession.RelativeOffset);
                    return;
                }
            }

            // 策略3：如果都没有成功，至少让列表滚动到大致位置
            // 使用保存的相对位置估算目标偏移
            var virtualizingPanel = listBox.FindDescendantOfType<VirtualizingStackPanel>();
            if (virtualizingPanel != null && model.CurrentSession.RelativePositionInCache.HasValue)
            {
                int firstRealized = virtualizingPanel.FirstRealizedIndex;
                int lastRealized = virtualizingPanel.LastRealizedIndex;
                int estimatedIndex = firstRealized +
                    (int)((lastRealized - firstRealized) * model.CurrentSession.RelativePositionInCache.Value);



                listBox.ScrollIntoView(estimatedIndex);
            }

        }


    }
      
    private void ScrollToLatestMessage()
    {


        if (MessagesListBox?.Items != null && MessagesListBox.Items.Count > 0)
        {


            if (MessagesListBox.IsAttachedToVisualTree())
            {
                var scrollViewer = MessagesListBox.GetScrollViewer();

                scrollViewer.ScrollToEnd();
                double maxY = Math.Max(0, scrollViewer.Extent.Height - scrollViewer.Viewport.Height) + scrollViewer.Offset.Y;
                scrollViewer.Offset = new Vector(scrollViewer.Offset.X, maxY);//第一次条转到底部，由于虚拟列表可能为完全渲染，导致高度不正确
              
                Avalonia.Threading.Dispatcher.UIThread.Invoke(() =>
                    {
                        MessagesListBox.ScrollIntoView(MessagesListBox.Items[^1]);

                        var newMaxy = Math.Max(0, scrollViewer.Extent.Height - scrollViewer.Viewport.Height) + scrollViewer.Offset.Y;//第二次获取高度，如果比第一次高，再次进行修正
                        if (newMaxy > maxY)
                        {

                            var items = scrollViewer.GetVirtualItems();

                            scrollViewer.Offset = new Vector(scrollViewer.Offset.X, newMaxy);//第一次条转到底部，由于虚拟列表可能为完全渲染，导致高度不正确

                            //listBox.ScrollIntoView(listBox.Items[^1]);


                        }
                        if (MessagesListBox.Opacity == 0)
                        {
                            MessagesListBox.Opacity = 1;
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



        var scrollViewer = MessagesListBox.FindDescendantOfType<ScrollViewer>();

      
        if (scrollViewer != null)
        {
            int targetIndex = Math.Clamp(chatViewModel.CurrentSession.FocusedIndex, 0, chatViewModel.CurrentSession.Messages.Count - 1);
            var targetMessage = chatViewModel.CurrentSession.Messages[targetIndex];

            // === 关键：等待 UI 完全更新后再操作 ===
            await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Render);
            // 先滚动到目标项（这是最可靠的起点）
            MessagesListBox.ScrollIntoView(targetIndex);
            MessagesListBox.Opacity = 1;

            // 等待滚动和布局真正稳定（Avalonia 缺少 ScrollCompleted，用小延迟+Render兜底）
            //    //await Task.Delay(10);
            await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Render);

            // 现在安全读取可视项
            var visibleItems = MessagesListBox.GetTrueVisibleContainers();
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



    }

    private void OnDetachedFromVisualTree(object sender, VisualTreeAttachmentEventArgs e)
    {
        SaveViewportState(MessagesListBox);
        // 控件从视觉树分离
        Cleanup();
    }
    private void Cleanup()
    {
        _scrollSubscription?.Dispose();
        _scrollSubscription = null;
        _messageScrollViewer = null;
        scrollToLatestToken?.Dispose();
        scrollToLatestToken = null;
    }

    protected override void OnUnloaded(RoutedEventArgs e)
    {
        base.OnUnloaded(e);
        this.AttachedToVisualTree -= OnAttachedToVisualTree;
        this.DetachedFromVisualTree -= OnDetachedFromVisualTree;
        scrollToLatestToken?.Dispose();
        scrollToLatestToken = null;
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
        var scrollViewer = MessagesListBox.FindDescendantOfType<ScrollViewer>();

        if (scrollViewer.Extent.Height - scrollViewer.Viewport.Height - scrollViewer.Offset.Y < 20)
        {
            MessagesListBox.ScrollIntoView(MessagesListBox.ItemCount - 1);
        }

    }
}