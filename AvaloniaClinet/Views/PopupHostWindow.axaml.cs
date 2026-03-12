using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using Avalonia.Threading;
using AvaloniaClinet.ViewModels;
using AvaloniaClinet.Views;
using IM.Application.Events;
using IM.Application.Publishers;
using IM.Core.Client;
using Prism.Ioc;
using ReactiveUI;
using SqlSugar;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AvaloniaClinet;

public partial class PopupHostWindow: Window
{
    TrayIcon trayIcon;
    private bool _isBlinking = false;
    private WindowIcon _normalIcon = new WindowIcon(AssetLoader.Open(new Uri("avares://AvaloniaClinet/Assets/avalonia-logo.ico")));
    private WindowIcon _alertIcon = new WindowIcon(AssetLoader.Open(new Uri("avares://AvaloniaClinet/Assets/Icons/selectmessage.png")));
    private CancellationTokenSource? _blinkCts;
    public PopupHostWindow()
    {
        InitializeComponent();

        //托盘图标
        trayIcon = new TrayIcon()
        {
            Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://AvaloniaClinet/Assets/avalonia-logo.ico"))),
            ToolTipText = "Avalonia Tray Icon ToolTip"
        };
        trayIcon.Menu = new NativeMenu
        {
            Items =
                {
                    new NativeMenuItem("打开主窗口") {Command  = ReactiveCommand.Create(ShowWindow_Click) },
                    new NativeMenuItem("退出") { Command =  ReactiveCommand.Create(Exit_Click)  }
                }
        };
        trayIcon.Clicked += TrayIcon_Clicked;
        var publisher =App.Current.Container.Resolve<IChatMessagePublisher>();
        publisher.SubscribeTrayIconMessage(ShowNewMessagesNotificationAsync);//订阅托盘事件
        publisher.SubscribeStopIconFlicker((obj,e) => {
            if (_blinkCts != null)
            {

                _blinkCts.Cancel();
                _blinkCts.Dispose();
                _isBlinking = false;
                this.Hide();
            }
            this.Topmost = false;
            return Task.CompletedTask;
        });
        this.Deactivated += (s, e) =>
        {
            this.Topmost = false;
            this.Hide();
        };


    }


    /// <summary>
    /// 显示窗口
    /// </summary>
    private void ShowWindow_Click()
    {

        if (App.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktopLifetime)
        {

            var window = (Window)desktopLifetime.MainWindow!;

            if (window is LoginWindow)
            {
                window.WindowState = WindowState.Normal;
            }
            else
            {
                window.WindowState = GlobalState.Instance.LastWindowStateBeforeMinimized;
            }
            window?.Show();

            window.Topmost = true;
            window.Topmost = false;
        }
    }

    /// <summary>
    /// 退出
    /// </summary>
    private void Exit_Click()
    {
        if (App.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktopLifetime)
        {
            var socketClient = App.Current.Container.Resolve<ISocketClient>();
            if (socketClient != null)
            {
                socketClient.Stop();
            }

            desktopLifetime.Shutdown();
        }
    }

    /// <summary>
    /// 对外暴露：显示新消息通知
    /// </summary>
    public Task ShowNewMessagesNotificationAsync(object obj, TrayIconMessageEventArgs eventArgs)
    {
        if (trayIcon == null) return Task.CompletedTask;

        // 可选：更新 Tooltip
        Dispatcher.UIThread.Invoke(() =>
        {
      
            trayIcon.ToolTipText = $"{eventArgs.Data.Title},你有未读消息,最新消息{eventArgs.Data.Message}";
           var message = ((MessagePopupViewModel)this.DataContext).Messages;
            if (eventArgs.Data.MessageType == IMChat.MessageType.ChatMs)
            {
                var msg=(MessagePopupModel)message.FirstOrDefault(x=>((MessagePopupModel)x)?.ConversationId==eventArgs.Data.ConversationId);
                if (msg != null)
                {
                    msg.UnreadCount += 1;
                    msg.LatestMessage = eventArgs.Data.Message;
                    msg.Time = eventArgs.Data.Time;
                }
                else {
                    message.Add(new MessagePopupModel
                    {
                        ConversationId = eventArgs.Data.ConversationId,
                        Title = eventArgs.Data.Title,
                        Time = eventArgs.Data.Time,
                        UnreadCount = 1,
                        LatestMessage = eventArgs.Data.Message,
                        MessageType = eventArgs.Data.MessageType
                    });
                }
         
            }
            else if (eventArgs.Data.MessageType == IMChat.MessageType.Friend)
            {
                message.Add(new MessagePopupFriendModel
                {
                 
                    Title = eventArgs.Data.Title,
                    Time = eventArgs.Data.Time,
                    RequestId = eventArgs.Data.RequestId,
                    FromUserId=eventArgs.Data.FromUserId,
                    LatestMessage = eventArgs.Data.Message,
                    MessageType = eventArgs.Data.MessageType
                });

            }
           
        });
       

        // 同时启动图标闪烁（参考之前实现）
        StartBlinking();
        return Task.CompletedTask;
    }
    /// <summary>
    /// 开启闪烁
    /// </summary>
    protected void StartBlinking()
    {
        if (_isBlinking || trayIcon == null || _normalIcon == null || _alertIcon == null)
            return;

        _isBlinking = true;
        _blinkCts = new CancellationTokenSource();


        _ = Task.Run(async () =>
        {
            bool useAlert = true;
            while (!_blinkCts.Token.IsCancellationRequested)
            {
                try
                {
                    await Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        trayIcon.Icon = useAlert ? _alertIcon : _normalIcon;
                    });

                    useAlert = !useAlert;
                    await Task.Delay(800, _blinkCts.Token); // 闪烁间隔
                }
                catch (OperationCanceledException) { break; }
            }

            // 退出时恢复为 normal 图标
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                trayIcon!.Icon = _normalIcon!;
                // 可选：更新 Tooltip
                Dispatcher.UIThread.Invoke(() =>
                {
                    trayIcon.ToolTipText = $"";
                });

            });
        }, _blinkCts.Token);
    }

    /// <summary>
    /// 点击闪烁
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TrayIcon_Clicked(object? sender, EventArgs e)
    {

        if (_isBlinking)
        {


            PositionPopup();
            this.Topmost = true;

        }
        else {
            _isBlinking = false;
            //_blinkCts?.Cancel();
            //_blinkCts?.Dispose();
            //_blinkCts = null;
            if (App.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktopLifetime)
            {

                var window = (Window)desktopLifetime.MainWindow!;

                if (window is LoginWindow)
                {
                    window.WindowState = WindowState.Normal;
                }
                else
                {
                    window.WindowState = GlobalState.Instance.LastWindowStateBeforeMinimized;
                    if (!window.IsVisible)
                    {
                        window.Show();
                    }
                }
                window?.Activate();


            }
        }

     

    }

    /// <summary>
    /// 弹出托盘列表
    /// </summary>
    /// <param name="popup"></param>
    private void PositionPopup()
    {
        var mainWindow = App.Current.Container.Resolve<MainWindow>();

        var screen = mainWindow.Screens;
        var primary = screen.Primary;
        if (primary != null)
        {
            var workArea = primary.WorkingArea;
            this.Position = new PixelPoint(
                (int)(workArea.X + workArea.Width - this.Width - 10),
                (int)(workArea.Y + workArea.Height - this.Height )
            );
        }

        this.Show();
    }


}