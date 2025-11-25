using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Avalonia.Xaml.Interactivity;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AvaloniaClinet.Behaviors
{
    /// <summary>
    /// 滚动位置行为
    /// </summary>
    public class ScrollPositionBehavior : Behavior<ListBox>
    {
        private ScrollViewer? _scrollViewer;
        private bool _isRestoring;
        private bool _isAttached;
        private bool _isScrollViewerInitialized;

        public static readonly StyledProperty<double> ScrollPositionProperty =
            AvaloniaProperty.Register<ScrollPositionBehavior, double>(nameof(ScrollPosition));

        public double ScrollPosition
        {
            get => GetValue(ScrollPositionProperty);
            set => SetValue(ScrollPositionProperty, value);
        }
   
        public static readonly StyledProperty<string> SessionIdProperty =
            AvaloniaProperty.Register<ScrollPositionBehavior, string>(nameof(SessionId));

        public string SessionId
        {
            get => GetValue(SessionIdProperty);
            set => SetValue(SessionIdProperty, value);
        }

        /// <summary>
        /// 当行为或熟悉附加到控件上，调用此方法  
        /// </summary>
        protected override void OnAttached()
        {

            base.OnAttached();

            if (AssociatedObject == null) return;

            _isAttached = true;
            Console.WriteLine($"🎯 ScrollPositionBehavior 已附加 - 会话: {SessionId}");

            // 监听控件加载到视觉树
            AssociatedObject.AttachedToVisualTree += OnAttachedToVisualTree;
            AssociatedObject.DetachedFromVisualTree += OnDetachedFromVisualTree;

            // 如果已经附加到视觉树，立即初始化
            if (AssociatedObject.IsAttachedToVisualTree())
            {
                InitializeScrollViewer();
            }
        }

        /// <summary>
        /// 控件移除，取消事件订阅，类似析构函数负责在行为结束生命周期时进行清理工作
        /// </summary>
        protected override void OnDetaching()
        {
            Console.WriteLine($"🎯 ScrollPositionBehavior 已分离 - 会话: {SessionId}");

            if (AssociatedObject != null)
            {
                AssociatedObject.AttachedToVisualTree -= OnAttachedToVisualTree;
                AssociatedObject.DetachedFromVisualTree -= OnDetachedFromVisualTree;
                AssociatedObject.LayoutUpdated -= OnLayoutUpdated; // 确保移除布局更新监听
            }

            DetachScrollViewer();
            _isAttached = false;
            _isScrollViewerInitialized = false;

            base.OnDetaching();
        }

        private void OnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
        {
            Console.WriteLine($"🎯 ListBox 已附加到视觉树 - 会话: {SessionId}");
            InitializeScrollViewer();
        }

        private void OnDetachedFromVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
        {
            Console.WriteLine($"🎯 ListBox 已从视觉树分离 - 会话: {SessionId}");
            DetachScrollViewer();
        }

        private void InitializeScrollViewer()
        {
            if (_isScrollViewerInitialized || AssociatedObject == null) return;

            Console.WriteLine($"🔍 开始初始化 ScrollViewer - 会话: {SessionId}");

            // 监听布局更新事件，在布局完成后查找 ScrollViewer
            AssociatedObject.LayoutUpdated += OnLayoutUpdated;
            _isScrollViewerInitialized = true;
        }

        private void OnLayoutUpdated(object? sender, EventArgs e)
        {
            if (_scrollViewer != null || AssociatedObject == null) return;

            // 在布局更新后查找 ScrollViewer
            _scrollViewer = AssociatedObject.GetVisualDescendants()
                .OfType<ScrollViewer>()
                .FirstOrDefault();

            if (_scrollViewer != null)
            {
                Console.WriteLine($"✅ ScrollViewer 已找到 - 会话: {SessionId}");
                Console.WriteLine($"   - 视口: {_scrollViewer.Viewport.Height:F1}");
                Console.WriteLine($"   - 内容: {_scrollViewer.Extent.Height:F1}");
                Console.WriteLine($"   - 偏移: {_scrollViewer.Offset.Y:F1}");

                // 绑定滚动事件
                _scrollViewer.ScrollChanged += OnScrollChanged;

                // 移除布局更新监听，避免重复查找
                AssociatedObject.LayoutUpdated -= OnLayoutUpdated;

                // 延迟恢复滚动位置，确保UI完全加载
                RestorePositionWithDelay();
            }
            else
            {
                Console.WriteLine($"⏳ 布局更新但未找到 ScrollViewer，继续等待... - 会话: {SessionId}");
            }
        }

        private void DetachScrollViewer()
        {
            if (_scrollViewer != null)
            {
                _scrollViewer.ScrollChanged -= OnScrollChanged;
                _scrollViewer = null;
                Console.WriteLine($"🔗 ScrollViewer 事件已解绑 - 会话: {SessionId}");
            }

            if (AssociatedObject != null)
            {
                AssociatedObject.LayoutUpdated -= OnLayoutUpdated;
            }

            _isScrollViewerInitialized = false;
        }

        private void OnScrollChanged(object? sender, ScrollChangedEventArgs e)
        {
            if (!_isRestoring && _scrollViewer != null && _isAttached)
            {
                var newPosition = _scrollViewer.Offset.Y;

                // 只有当滚动位置变化较大时才更新，避免频繁绑定更新
                if (Math.Abs(ScrollPosition - newPosition) > 1.0)
                {
                    ScrollPosition = newPosition;
                  
                    Console.WriteLine($"📏 滚动位置已保存: {newPosition:F1} - 会话: {SessionId}");
                }
            }
        }

        private void RestorePositionWithDelay()
        {
            if (_scrollViewer == null) return;

            // 使用 Dispatcher 延迟恢复，确保UI完全渲染
            Dispatcher.UIThread.Post(() =>
            {
          
                if (_isAttached && Math.Abs(ScrollPosition) > 0.001)
                {
                    RestorePosition();
                }
            }, DispatcherPriority.Background);
        }

        private void RestorePosition()
        {
            if (_scrollViewer == null || !_isAttached) return;

            //if (Math.Abs(ScrollPosition) > 0.001)
            //{
                _isRestoring = true;

                try
                {
                    Console.WriteLine($"🔄 正在恢复滚动位置: {ScrollPosition:F1},最大高度:{_scrollViewer.Extent.Height},偏移高度：{_scrollViewer.Offset.Y} - 会话: {SessionId}");
                    _scrollViewer.Offset = new Vector(0, ScrollPosition);
                
                    // 使用 Dispatcher 延迟重置标志
                    Dispatcher.UIThread.Post(() =>
                    {
                        _isRestoring = false;
                        Console.WriteLine($"✅ 滚动位置恢复完成 - 会话: {SessionId}");
                    }, DispatcherPriority.Background);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ 恢复滚动位置失败: {ex.Message},最大高度:{_scrollViewer.Extent.Height} - 会话: {SessionId}");
                    _isRestoring = false;
                }
            //}
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property == ScrollPositionProperty && !_isRestoring && _isAttached)
            {
                // 只有当值真正改变时才恢复位置
                var oldValue = change.OldValue is double old ? old : 0;
                var newValue = change.NewValue is double @new ? @new : 0;

                if (Math.Abs(oldValue - newValue) > 0.1)
                {
                    Console.WriteLine($"🔔 ScrollPosition 属性变化: {oldValue:F1} -> {newValue:F1} - 会话: {SessionId}");
                    RestorePosition();
                }
            }
        }

        /// <summary>
        /// 手动重新查找 ScrollViewer（用于调试）
        /// </summary>
        public void ReinitializeScrollViewer()
        {
            Console.WriteLine($"🔧 手动重新初始化 ScrollViewer - 会话: {SessionId}");
            DetachScrollViewer();
            InitializeScrollViewer();
        }
    }
}