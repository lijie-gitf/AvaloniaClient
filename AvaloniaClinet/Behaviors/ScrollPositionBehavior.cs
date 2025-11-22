using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Avalonia.Xaml.Interactivity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

        protected override void OnAttached()
        {
            base.OnAttached();

            if (AssociatedObject == null) return;

            _isAttached = true;

            // 监听控件加载到视觉树
            AssociatedObject.AttachedToVisualTree += OnAttachedToVisualTree;
            AssociatedObject.DetachedFromVisualTree += OnDetachedFromVisualTree;

            // 如果已经附加到视觉树，立即初始化
            if (AssociatedObject.IsAttachedToVisualTree())
            {
                InitializeScrollViewer();
            }
        }

        protected override void OnDetaching()
        {
            if (AssociatedObject != null)
            {
                AssociatedObject.AttachedToVisualTree -= OnAttachedToVisualTree;
                AssociatedObject.DetachedFromVisualTree -= OnDetachedFromVisualTree;
            }

            DetachScrollViewer();
            _isAttached = false;

            base.OnDetaching();
        }

        private void OnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
        {
            InitializeScrollViewer();
        }

        private void OnDetachedFromVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
        {
            DetachScrollViewer();
        }

        private void InitializeScrollViewer()
        {
            if (_scrollViewer != null || AssociatedObject == null) return;

            _scrollViewer = AssociatedObject.GetVisualDescendants()
                .OfType<ScrollViewer>()
                .FirstOrDefault();

            if (_scrollViewer != null)
            {
                _scrollViewer.ScrollChanged += OnScrollChanged;
                Console.WriteLine($"✅ ScrollViewer 已找到 - 会话: {SessionId}");

                // 延迟恢复滚动位置，确保UI完全加载
                RestorePositionWithDelay();
            }
            else
            {
                Console.WriteLine($"❌ 未找到 ScrollViewer - 会话: {SessionId}");
            }
        }

        private void DetachScrollViewer()
        {
            if (_scrollViewer != null)
            {
                _scrollViewer.ScrollChanged -= OnScrollChanged;
                _scrollViewer = null;
            }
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
                    Console.WriteLine($"📏 保存滚动位置: {newPosition:F1} - 会话: {SessionId}");
                }
            }
        }

        private void RestorePositionWithDelay()
        {
            if (_scrollViewer == null) return;

            // 使用定时器延迟恢复，确保UI完全渲染
            var timer = new System.Timers.Timer(100);
            timer.Elapsed += (s, e) =>
            {
                timer.Stop();
                timer.Dispose();

                Dispatcher.UIThread.Post(() =>
                {
                    if (_isAttached && Math.Abs(ScrollPosition) > 0.001)
                    {
                        RestorePosition();
                    }
                });
            };
            timer.Start();
        }

        private void RestorePosition()
        {
            if (_scrollViewer == null || !_isAttached) return;

            if (Math.Abs(ScrollPosition) > 0.001)
            {
                _isRestoring = true;

                try
                {
                    _scrollViewer.Offset = new Vector(0, ScrollPosition);
                    Console.WriteLine($"🎯 恢复滚动位置: {ScrollPosition:F1} - 会话: {SessionId}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ 恢复滚动位置失败: {ex.Message}");
                }

                // 短暂延迟后重置标志
                var timer = new System.Timers.Timer(50);
                timer.Elapsed += (s, e) =>
                {
                    timer.Stop();
                    timer.Dispose();
                    _isRestoring = false;
                };
                timer.Start();
            }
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
                    RestorePosition();
                }
            }
        }
    }
}
