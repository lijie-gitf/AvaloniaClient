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
        SendMessageCommand = ReactiveCommand.Create<string>(AddNewTextMessage);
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

    private void AddNewTextMessage(string message)
    {

        Grid grid = new Grid();
        grid.ColumnDefinitions = new ColumnDefinitions {  new ColumnDefinition(GridLength.Auto),
           new ColumnDefinition(new GridLength(40, GridUnitType.Pixel))};// 自动宽度
        grid.Margin = new Thickness(0,10);
        grid.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right;
        Border border = new Border();
        border.MaxWidth = 400;
        border.Background = new SolidColorBrush(Avalonia.Media.Color.FromRgb(149, 236, 105));
        border.CornerRadius = new CornerRadius(4,4,4,4);
        border.Margin = new Thickness(0,0,10,0);
        grid.Children.Add(border);
        Grid.SetColumn(border, 0);
        TextBlock textBlock = new TextBlock();
        
        textBlock.Text = SendMessage;
        textBlock.FontSize=14;
        textBlock.Foreground = new SolidColorBrush(Avalonia.Media.Color.FromRgb(10, 10, 10));
        textBlock.Padding = new Thickness(12,8);
        border.Child = textBlock;
        var mainView = _window.FindControl<MainView>("MainView");
        var chatView = mainView.FindControl<ChatControlView>("ChatControlView");
        var stk= chatView.FindControl<StackPanel>("HistoricalArea");
        stk.Children.Add(grid);
        Border myBorder = new Border();
        myBorder.Width = 32;
        myBorder.Height = 32;
        myBorder.Background = new SolidColorBrush(Avalonia.Media.Color.FromRgb(255, 183, 0));
        TextBlock mytextBlock = new TextBlock();
        mytextBlock.Foreground = new SolidColorBrush(Avalonia.Media.Color.FromRgb(255, 255, 255));
        mytextBlock.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center;
        mytextBlock.Text = "我";
        myBorder.Child= mytextBlock;
        grid.Children.Add(myBorder);
        Grid.SetColumn(myBorder, 1);
        SendMessage = string.Empty;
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
