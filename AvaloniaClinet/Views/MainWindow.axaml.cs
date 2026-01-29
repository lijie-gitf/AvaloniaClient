using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using AvaloniaClinet.ViewModels;
using System;


namespace AvaloniaClinet.Views;

public partial class MainWindow : Window
{
    private bool _isResizing = false;
    private WindowEdge _currentResizeEdge;
    protected bool _resizeDrag;

    private const int EdgeTolerance = 1;





    public MainWindow()
    {
        InitializeComponent();
        this.PropertyChanged += OnWindowStateChanged;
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

    #region 重写事件

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        var _mainWindowModel = this.DataContext as MainWindowModel;
        if (e.Source is Border)
        {
            var border = (Border)e.Source;
            if (border.Name == "manViewBorder" || border.Name == "leftBorder")
            {
                this.BeginMoveDrag(e);
            }
            else{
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

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        _resizeDrag = false;
    }
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        UpdateCursor(e.GetPosition(this));
    }

   

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
    }
    #endregion


    #region 辅组方法


    // 获取页面内的控件

    private void UpdateCursor(Point position)
    {
        var width = this.Bounds.Width;
        var height = this.Bounds.Height;

        // 判断鼠标是否在左边缘
        if (position.X <= EdgeTolerance)
        {
            _resizeDrag = true;
            if (position.Y <= EdgeTolerance)
            {
                SetCursor(StandardCursorType.TopLeftCorner, WindowEdge.NorthWest);
            }
            else if (position.Y >= height - EdgeTolerance)
            {
                SetCursor(StandardCursorType.BottomLeftCorner, WindowEdge.SouthWest);
            }
            else
            {
                SetCursor(StandardCursorType.LeftSide, WindowEdge.West);
            }
        }
        // 判断右边缘
        else if (position.X >= width - EdgeTolerance)
        {
            _resizeDrag = true;
            if (position.Y <= EdgeTolerance)
            {
                SetCursor(StandardCursorType.TopRightCorner, WindowEdge.NorthEast);
            }
            else if (position.Y >= height - EdgeTolerance)
            {
                SetCursor(StandardCursorType.BottomRightCorner, WindowEdge.SouthEast);
            }
            else
            {
                SetCursor(StandardCursorType.RightSide, WindowEdge.East);
            }
        }
        // 判断上边缘
        else if (position.Y <= EdgeTolerance)
        {
            _resizeDrag = true;
            SetCursor(StandardCursorType.TopSide, WindowEdge.North);
        }
        // 判断下边缘
        else if (position.Y >= height - EdgeTolerance)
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






