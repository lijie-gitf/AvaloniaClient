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

    public ICommand SendMessageCommand { get; }
    public ICommand MinimizeCommand { get; }
    public ICommand MaximizeCommand { get; }
    public ICommand CloseCommand { get; }

    public MainViewModel()
    {
        MinimizeCommand = ReactiveCommand.Create(MinimizeWindow);
        MaximizeCommand = ReactiveCommand.Create(ToggleMaximizeWindow);
        CloseCommand = ReactiveCommand.Create(CloseWindow);
 
    }
    public void SetWindow(Window window)
    {
        _window = window;
    }

    private void MinimizeWindow()
    {
        this.Teststr = "guan bi l";
        _window.WindowState = WindowState.Minimized;
    }

  
    private void ToggleMaximizeWindow()
    {
        if (_window != null)
        {
            _window.WindowState = _window.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
        }
    }

    private void CloseWindow()
    {
        _window?.Close();
    }

}
