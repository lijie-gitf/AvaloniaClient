using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaClinet.ViewModels;

namespace AvaloniaClinet;

public partial class TextMessageView : UserControl
{
    public TextMessageView()
    {
        InitializeComponent();

        this.MessageBorder.PointerEntered += MessageBorder_PointerEntered;
        this.MessageBorder.PointerExited += MessageBorder_PointerExited;

    }

    /// <summary>
    /// 鼠标进入聊天消息触发
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void MessageBorder_PointerExited(object? sender, Avalonia.Input.PointerEventArgs e)
    {
     
        if (DataContext is TextMessageViewModel vm)
            vm.IstVisibleTimestamp = false;
    }
    /// <summary>
    /// 鼠标移除聊天消息触发
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void MessageBorder_PointerEntered(object? sender, Avalonia.Input.PointerEventArgs e)
    {
        if (DataContext is TextMessageViewModel vm)
            vm.IstVisibleTimestamp = true;
    }
}