using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using AvaloniaClinet.Views;
using ReactiveUI;
using System.Drawing;
using System.Windows.Input;

namespace AvaloniaClinet.ViewModels;

public class MainViewModel : ViewModelBase
{
    private Window? _window;


    private string _teststr = "123";

    public string Teststr
    {
        get => _teststr;
        set => this.RaiseAndSetIfChanged(ref _teststr, value);
    }

    public string _sendMessage;
    public string SendMessage
    {
        get => _sendMessage;
        set => this.RaiseAndSetIfChanged(ref _sendMessage, value);
    }


    public MainViewModel()
    {
     
 
    }


  


}
