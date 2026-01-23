using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaClinet.ViewModels;
using System;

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
    /// <summary>
    /// 页面离开
    /// </summary>
    /// <param name="e"></param>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
      
    }

    /// <summary>
    /// 页面加载
    /// </summary>
    /// <param name="e"></param>
    protected override void OnUnloaded(RoutedEventArgs e)
    {
        base.OnUnloaded(e);

    }
}