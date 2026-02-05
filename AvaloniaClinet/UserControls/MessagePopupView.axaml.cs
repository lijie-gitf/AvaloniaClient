using Avalonia.Controls;
using AvaloniaClinet.ViewModels;
using Prism.Ioc;

namespace AvaloniaClinet;

public partial class MessagePopupView: UserControl
{
    public MessagePopupView()
    {
        InitializeComponent();
        this.DataContext = App.Current.Container.Resolve<MessagePopupViewModel>();
    }
}