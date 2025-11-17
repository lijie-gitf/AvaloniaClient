using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AvaloniaClinet;

public partial class ChatControlView : UserControl
{
    public Border? TopPanel => this.FindControl<Border>("topPanel");
    public ChatControlView()
    {
        InitializeComponent();
    }
}