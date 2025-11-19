using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaClinet.ViewModels;
using System.Threading;

namespace AvaloniaClinet;

public partial class ChatControlView : UserControl
{

    private ListBox _messagesListBox;
    public ChatControlView()
    {
        InitializeComponent();
        this.DataContext = new ChatViewModel();
        // 在控件加载完成后获取引用
        this.AttachedToVisualTree += OnAttachedToVisualTree;
    }

    private void OnAttachedToVisualTree(object sender, VisualTreeAttachmentEventArgs e)
    {
        // 找到消息列表框
        _messagesListBox = this.FindControl<ListBox>("MessagesListBox");

        if (DataContext is ChatViewModel viewModel)
        {
            // 订阅消息集合变化事件，自动滚动到底部
            viewModel.Messages.CollectionChanged += (s, args) =>
            {
                if (args.NewItems != null && args.NewItems.Count > 0)
                {
                    // 延迟执行以确保UI已更新
                    Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                    {
                        ScrollToLatestMessage();
                    }, Avalonia.Threading.DispatcherPriority.Background);
                }
            };

            // 初始滚动到底部
            ScrollToLatestMessage();
        }
    }

    private void ScrollToLatestMessage()
    {
        if (_messagesListBox?.Items != null && _messagesListBox.Items.Count > 0)
        {
            _messagesListBox.ScrollIntoView(_messagesListBox.Items.Count - 1);
        }
    }
}