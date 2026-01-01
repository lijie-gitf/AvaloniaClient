using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaClinet.ViewModels;
using ReactiveUI;
using System;
using System.Linq;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;

namespace AvaloniaClinet;

public partial class ChatControlView : UserControl
{
    private IDisposable _dataContextSubscription;
    private ListBox _messagesListBox;
    private ChatViewModel _chatViewModel;
    private ScrollViewer _messageScrollViewer;
    private IDisposable _scrollSubscription;

    public ListBox listBox => MessagesListBox;
    public ChatControlView()
    {
        InitializeComponent();

        // 在控件加载完成后获取引用

        this.AttachedToVisualTree += OnAttachedToVisualTree;
        this.DetachedFromVisualTree += OnDetachedFromVisualTree;
    }

 
    private void SetupSubscriptions()
    {
        // 延迟查找 ScrollViewer
        DispatcherTimer.RunOnce(() =>
        {
            _messageScrollViewer = MessagesListBox.GetVisualDescendants()
                 .OfType<ScrollViewer>()
                 .FirstOrDefault();

            if (_messageScrollViewer != null)
            {
                // 监听滚动
                _scrollSubscription= _messageScrollViewer.GetObservable(ScrollViewer.OffsetProperty)
                    .Throttle(TimeSpan.FromMilliseconds(300))
                    .Where(offset => offset.Y <= 100)//滚动才会触发
                    .Subscribe(_ => LoadHistory())
                 ;
            }
        }, TimeSpan.FromMilliseconds(200));
    }

    public void LoadHistory()
    {
        Console.WriteLine("查询历史消息");
    }
    private void OnAttachedToVisualTree(object sender, VisualTreeAttachmentEventArgs e)
    {
        SetupSubscriptions();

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
}