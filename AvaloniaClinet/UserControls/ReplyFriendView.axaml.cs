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
            
                //if (this.VisualRoot is Window window)
                //{
                //    window?.Close();
                //}
               viewModel.CloseRequested += (sender, args) => {
                   var topLevel = TopLevel.GetTopLevel(this);
                   if (topLevel is Window window)
                   {
                       window?.Close();
                   }
               };
            }
        };
    }
}