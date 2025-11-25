using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using AvaloniaClinet.ViewModels;
using ReactiveUI;
using System;
using System.Linq;
using System.Reactive.Linq;
using System.Threading;

namespace AvaloniaClinet;

public partial class ChatControlView : UserControl
{
    private IDisposable _dataContextSubscription;
    private ListBox _messagesListBox;
    private ChatViewModel _chatViewModel;
    public ChatControlView()
    {
        InitializeComponent();


        
        // 在控件加载完成后获取引用

        //this.AttachedToVisualTree += OnAttachedToVisualTree;

    }

    private void OnAttachedToVisualTree(object sender, VisualTreeAttachmentEventArgs e)
    {
        // 找到消息列表框
        _messagesListBox = this.FindControl<ListBox>("MessagesListBox");
        // 在窗口或用户控件的构造函数中
    
    
        if (DataContext is ChatViewModel viewModel)
        {
            _chatViewModel = viewModel;
            // 订阅消息集合变化事件，自动滚动到底部
            viewModel.CurrentSession.Messages.CollectionChanged += (s, args) =>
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
            //ScrollToLatestMessage();
        }
    }

    private void ScrollToLatestMessage()
    {

        if (_messagesListBox?.Items != null && _messagesListBox.Items.Count > 0)
        {
            
            _messagesListBox.ScrollIntoView(_messagesListBox.Items.Count - 1);
        }
    }

    private void MessagesListBox_ActualThemeVariantChanged(object? sender, System.EventArgs e)
    {
    }

    private void OnListBoxScrollChanged(object? sender, ScrollChangedEventArgs e)
    {
        Console.WriteLine($"触发滚动事件:{32131}");
    }
}