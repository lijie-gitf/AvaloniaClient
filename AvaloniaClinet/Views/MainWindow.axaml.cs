using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using AvaloniaClinet.Common;
using AvaloniaClinet.ViewModels;
using IM.Application.Publishers;
using Prism.Ioc;
using Prism.Navigation.Regions;
using System;
using System.Threading.Tasks;


namespace AvaloniaClinet.Views;

public partial class MainWindow : Window
{
    private bool _isResizing = false;
    private WindowEdge _currentResizeEdge;
    protected bool _resizeDrag;

    

    private IntPtr _hwnd;
    private const int ResizeBorderThickness = 8; // 边缘热区厚度（像素）
    private WindowEdge? _currentEdge = null; // 当前鼠标所在的边缘


    public MainWindow()
    {
        InitializeComponent();
        this.PropertyChanged += OnWindowStateChanged;
        RegionManager.SetRegionManager(this, App.Current.Container.Resolve<IRegionManager>());
        RegionManager.UpdateRegions();

    }


    private void OnWindowStateChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        // 只有当窗口不是最小化状态时，才更新保存的状态
        if (this.WindowState != WindowState.Minimized)
        {
            if (e.Property == Window.WindowStateProperty)
            {
                var newState = (WindowState)e.NewValue!;
                if (newState == WindowState.Minimized)
                {
                    // 在最小化前，保存上一个“有效”状态（排除 Minimized）
                    if (GlobalState.Instance.LastWindowStateBeforeMinimized != WindowState.Minimized)
                    {
                        // 实际上这里 e.OldValue 就是之前的状态
                        GlobalState.Instance.LastWindowStateBeforeMinimized = (WindowState)e.OldValue!;
                    }

                    // 隐藏窗口（例如用于托盘应用）
                    this.Hide();
                }
                else if (newState == WindowState.Normal || newState == WindowState.Maximized)
                {
                    // 更新当前有效状态
                    GlobalState.Instance.LastWindowStateBeforeMinimized = newState;
                }
               
            }

        }
        GlobalState.UpdateMainViewBorderCornerRadius(this.WindowState);
        

    }
    protected override void OnClosing(WindowClosingEventArgs e)
    {
        //base.OnClosing(e);
        e.Cancel = true; // 取消关闭
        this.Hide();//隐藏到托盘
    }

    #region 重写事件

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        // 获取 HWND（仅 Windows）
        if (OperatingSystem.IsWindows())
        {
            var handle = this.TryGetPlatformHandle()?.Handle;
            if (handle != null)
            {
                _hwnd= handle.Value; // 在 Windows 上就是 HWND
                //订阅工具栏闪烁事件
                var publisher = App.Current.Container.Resolve<IChatMessagePublisher>();
                publisher.SubscribeToolTaskMessage((obj, e) => {

                    WindowsTaskbarHelper.FlashWindowUntilFocused(_hwnd);
                    return Task.CompletedTask;
                });

                this.Activated += (obj,e) =>
                {
                    StopTaskbarBlinking();//窗口激活取消闪烁
                };
            }
            
           
        }
       
    }
  
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        var _mainWindowModel = this.DataContext as MainWindowModel;
        var point = e.GetCurrentPoint(this);
        if (_currentEdge.HasValue && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            Console.WriteLine("改版大小");
            BeginResizeDrag(_currentEdge.Value, e);
        }
        else if (e.Source is Border)
        {
            var border = (Border)e.Source;
            Console.WriteLine(_resizeDrag);
            if (border.Name == "manViewBorder" || border.Name == "leftBorder" || border.Name == "topBorder")
            {
                this.BeginMoveDrag(e);
            }
            
         
        }
        //if (_mainWindowModel != null && _mainWindowModel.CurrentPage is LoginViewModel)
        //{
        //    this.BeginMoveDrag(e);
        //}
        //else if (_mainWindowModel != null && _mainWindowModel.CurrentPage is MainViewModel)
        //{
   
        //    //var manViewBorder = this.FindControlInPage<Border>("manViewBorder");
        //    //var leftBorder = this.FindControlInPage<Border>("leftBorder");
        //    //this.BeginMoveDrag(e);
        //}

        //var point = e.GetCurrentPoint(this);
        //var mainView = this.FindControl<UserControl>("MainView");
        //if (mainView != null)
        //{
        //    var manViewBorder = mainView.FindControl<Border>("manViewBorder");
        //    var leftBorder = mainView.FindControl<Border>("leftBorder");

        //    //var mainView = this.FindControl<UserControl>("MainView");

        //    // 检查是否是左键按下且在边缘区域
        //    if (point.Properties.IsLeftButtonPressed && _resizeDrag)
        //    {

        //        BeginResizeDrag(_currentResizeEdge, e);

        //    }
        //    else if (e.Pointer.Type == Avalonia.Input.PointerType.Mouse && (e.Source == manViewBorder || e.Source == leftBorder))
        //    {

        //        this.BeginMoveDrag(e);
        //    }
        //}


        base.OnPointerPressed(e);
    }
    /// <summary>
    /// 停止闪烁（窗口激活时自动停止，也可手动调用）
    /// </summary>
    public void StopTaskbarBlinking()
    {
        if (_hwnd != IntPtr.Zero)
        {
            WindowsTaskbarHelper.StopFlashing(_hwnd);
        }
       
    }



    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        // 只有当左键松开时才重置状态
        if (e.InitialPressMouseButton == MouseButton.Left)
        {
            _currentEdge = null;           // 清除当前边缘状态
           
        }
        Cursor = new Cursor(StandardCursorType.Arrow); // 恢复默认光标
    }
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        var position = e.GetPosition(this);
        var edge = GetWindowEdge(position);

        if (edge != _currentEdge)
        {
            _currentEdge = edge;
            UpdateCursor(e.GetPosition(this));
        }
       
    }

   

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
    }
    #endregion


    #region 辅组方法


    // 获取页面内的控件
    private WindowEdge? GetWindowEdge(Point position)
    {
        double width = Bounds.Width;
        double height = Bounds.Height;

        bool isTop = position.Y <= ResizeBorderThickness;
        bool isBottom = position.Y >= height - ResizeBorderThickness;
        bool isLeft = position.X <= ResizeBorderThickness;
        bool isRight = position.X >= width - ResizeBorderThickness;

        // 优先判断角落（因为角落同时满足两个条件）
        if (isTop && isLeft) return WindowEdge.NorthWest;
        if (isTop && isRight) return WindowEdge.NorthEast;
        if (isBottom && isLeft) return WindowEdge.SouthWest;
        if (isBottom && isRight) return WindowEdge.SouthEast;

        // 判断边缘
        if (isTop) return WindowEdge.North;
        if (isBottom) return WindowEdge.South;
        if (isLeft) return WindowEdge.West;
        if (isRight) return WindowEdge.East;

        return null; // 不在边缘
    }
    private void UpdateCursor(Point position)
    {
        var width = this.Bounds.Width;
        var height = this.Bounds.Height;

        // 判断鼠标是否在左边缘
        if (position.X <= ResizeBorderThickness)
        {
            _resizeDrag = true;
            if (position.Y <= ResizeBorderThickness)
            {
                SetCursor(StandardCursorType.TopLeftCorner, WindowEdge.NorthWest);
            }
            else if (position.Y >= height - ResizeBorderThickness)
            {
                SetCursor(StandardCursorType.BottomLeftCorner, WindowEdge.SouthWest);
            }
            else
            {
                SetCursor(StandardCursorType.LeftSide, WindowEdge.West);
            }
        }
        // 判断右边缘
        else if (position.X >= width - ResizeBorderThickness)
        {
            _resizeDrag = true;
            if (position.Y <= ResizeBorderThickness)
            {
                SetCursor(StandardCursorType.TopRightCorner, WindowEdge.NorthEast);
            }
            else if (position.Y >= height - ResizeBorderThickness)
            {
                SetCursor(StandardCursorType.BottomRightCorner, WindowEdge.SouthEast);
            }
            else
            {
                SetCursor(StandardCursorType.RightSide, WindowEdge.East);
            }
        }
        // 判断上边缘
        else if (position.Y <= ResizeBorderThickness)
        {
            _resizeDrag = true;
            SetCursor(StandardCursorType.TopSide, WindowEdge.North);
        }
        // 判断下边缘
        else if (position.Y >= height - ResizeBorderThickness)
        {
            _resizeDrag = true;
            SetCursor(StandardCursorType.BottomSide, WindowEdge.South);
        }
        else
        {
            _resizeDrag = false;
            // 不在边缘，恢复默认光标
            SetCursor(StandardCursorType.Arrow, WindowEdge.NorthWest);
        }
    }

    private void SetCursor(StandardCursorType cursorType, WindowEdge edge)
    {
        if (this.Cursor == null || !this.Cursor.Equals(new Cursor(cursorType)))
        {
            this.Cursor = new Cursor(cursorType);
        }
        _currentResizeEdge = edge;
    }
    #endregion




}






