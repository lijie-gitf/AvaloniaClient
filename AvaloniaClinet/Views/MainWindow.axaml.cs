using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using AvaloniaClinet.ViewModels;
using System;
using Avalonia.Platform;
using Avalonia.Media;


namespace AvaloniaClinet.Views;

public partial class MainWindow : Window
{
    private bool _isResizing = false;
    private WindowEdge _currentResizeEdge;
    protected bool _resizeDrag;

    private const int EdgeTolerance = 4;




    private bool _isMouseDown = false;

    private Border manViewBorder;

    private Border leftBorder;
    public MainWindow()
    {
        InitializeComponent();
 
        var mainView = this.FindControl<UserControl>("MainView");
        if (mainView != null)
        {
            manViewBorder=mainView.FindControl<Border>("manViewBorder");

           leftBorder= mainView.FindControl<Border>("leftBorder");
        }

    }

    #region 重写事件

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        var point = e.GetCurrentPoint(this);
        var mainView = this.FindControl<UserControl>("MainView");

        // 检查是否是左键按下且在边缘区域
        //if (point.Properties.IsLeftButtonPressed && _resizeDrag)
        //{
            
        //    BeginResizeDrag(_currentResizeEdge, e);//在11.3.9版本不行了

        //}
         if (e.Pointer.Type == Avalonia.Input.PointerType.Mouse && (e.Source == manViewBorder || e.Source == leftBorder))
        {

            this.BeginMoveDrag(e);
        }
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






