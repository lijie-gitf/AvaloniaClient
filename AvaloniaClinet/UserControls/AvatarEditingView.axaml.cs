using Avalonia.Controls;
using AvaloniaClinet.ViewModels;
using System;

namespace AvaloniaClinet;

public partial class AvatarEditingView : UserControl
{
    public AvatarEditingView()
    {
        InitializeComponent();
    }

    private void OnDragDelta(object? sender, Avalonia.Input.VectorEventArgs e)
    {
        var viewModel = DataContext as AvatarEditingViewModel;
        if (viewModel != null)
        {
            // 调用 MoveImage，传递水平和垂直的移动量
            viewModel.MoveImage(e.Vector.X, e.Vector.Y);
        }
    }
    private void OnImageSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (DataContext is AvatarEditingViewModel vm)
        {
            // 更新 ViewModel 中的实际显示尺寸
            vm.ImageRenderedWidth = e.NewSize.Width;
            vm.ImageRenderedHeight = e.NewSize.Height;
        }
    }

}