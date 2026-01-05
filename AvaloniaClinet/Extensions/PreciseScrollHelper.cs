using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Extensions
{
    public class PreciseScrollHelper
    {
        private readonly ListBox _targetListBox;

        public PreciseScrollHelper(ListBox listBox)
        {
            _targetListBox = listBox;
        }

        /// <summary>
        /// 精准滚动到指定项，并将其置于视口内期望的垂直位置。
        /// </summary>
        /// <param name="targetIndex">目标项的索引</param>
        /// <param name="viewportRelativeY">目标项在视口中的目标相对Y位置 (0=顶部, 1=底部, 0.5=中部)。默认为0（顶部）。</param>
        /// <param name="timeoutMs">最大等待时间（毫秒）</param>
        public async Task<bool> ScrollToIndexPreciseAsync(int targetIndex, double viewportRelativeY = 0.0, int timeoutMs = 1500)
        {
            if (_targetListBox == null || targetIndex < 0 || targetIndex >= _targetListBox.ItemCount)
                return false;

            var scrollViewer = _targetListBox.FindDescendantOfType<ScrollViewer>();
            if (scrollViewer == null) return false;

            // 1. 确保项进入可视区域（触发虚拟化）
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                _targetListBox.ScrollIntoView(targetIndex);
            }, DispatcherPriority.Background);

            // 2. 等待并获取精确位置
            var startTime = DateTime.Now;
            while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
            {
                bool isReady = await Dispatcher.UIThread.InvokeAsync(() =>
                {
                    // 2a. 获取容器
                    var targetContainer = _targetListBox.ContainerFromIndex(targetIndex) as Control;
                    if (targetContainer == null || !targetContainer.IsVisible)
                        return false;

                    // 2b. 检查容器布局是否完成
                    if (targetContainer.Bounds.Height <= 0 || double.IsNaN(targetContainer.Bounds.Height))
                    {
                        targetContainer.InvalidateMeasure();
                        targetContainer.InvalidateArrange();
                        return false;
                    }

                    // 2c. **关键修正**：使用 TranslatePoint 获取相对位置
                    var relativePoint = targetContainer.TranslatePoint(new Point(0, 0), scrollViewer);
                    if (!relativePoint.HasValue) return false;

                    // 2d. 记录位置信息（传递给外部使用）
                    var finalPosition = (Top: relativePoint.Value.Y, Height: targetContainer.Bounds.Height);

                    // 2e. 计算最终偏移
                    double desiredViewportY = (scrollViewer.Viewport.Height - finalPosition.Height) * viewportRelativeY;
                    double targetOffset = finalPosition.Top - desiredViewportY;

                    // 2f. 应用最终偏移
                    double maxOffset = Math.Max(0, scrollViewer.Extent.Height - scrollViewer.Viewport.Height);
                    targetOffset = Math.Max(0, Math.Min(targetOffset, maxOffset));
                    scrollViewer.Offset = new Vector(scrollViewer.Offset.X, targetOffset);

                    return true;
                }, DispatcherPriority.Render);

                if (isReady)
                {
                    Console.WriteLine($"[PreciseScroll] 成功！索引 {targetIndex} 已精确滚动。");
                    return true;
                }

                // 等待后重试
                await Task.Delay(CalculateBackoffDelay((DateTime.Now - startTime).TotalMilliseconds, timeoutMs));
            }

            // 超时后备方案
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                _targetListBox.ScrollIntoView(targetIndex);
            }, DispatcherPriority.Background);
            return false;
        }
        private int CalculateBackoffDelay(double elapsedMs, int timeoutMs)
        {
            // 动态退避延迟：随着等待时间变长，检查间隔也变长
            if (elapsedMs > timeoutMs * 0.8) return 50;  // 最后阶段慢一点
            if (elapsedMs > timeoutMs * 0.5) return 30;
            return 16; // 开始阶段快速检查（约60fps）
        }
    }
}
