using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using AvaloniaClinet.ViewModels;

namespace AvaloniaClinet;

public partial class ReplyFriendView: UserControl
{
    public ReplyFriendView()
    {
        InitializeComponent();
        DataContextChanged += (s, e) =>
        {
            if (DataContext is ReplyFriendViewModel viewModel)
            {
                viewModel.CloseRequested += (sender, args) => ((Window)this.GetVisualRoot())?.Close();
            }
        };
    }
}