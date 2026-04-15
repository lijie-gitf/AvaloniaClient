using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.VisualTree;
using AvaloniaClinet.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AvaloniaClinet
{
    public static class ControlExtensions
    {

        /// <summary>
        /// 获取listbox虚拟列表可视区的数据
        /// </summary>
        /// <param name="listBox"></param>
        /// <returns></returns>
        public static List<T> GetVirtualItems<T>(this ListBox listBox)
        {
          

            var panel = listBox.ItemsPanelRoot as Panel;

            var items = panel.Children.OfType<T>().ToList();


            return items;

        }

        //public static int GetLastFullyVisibleIndex(this ListBox listBox)
        //{
        //    var scrollViewer = listBox.FindDescendantOfType<ScrollViewer>();
        //    if (scrollViewer == null) return -1;

        //    var itemsPresenter = listBox.FindDescendantOfType<ItemsPresenter>();
        //    if (itemsPresenter == null) return -1;

        //    var virtualizingPanel = itemsPresenter.FindDescendantOfType<VirtualizingStackPanel>();
        //    if (virtualizingPanel == null) return -1;

        //    // 获取滚动位置和可视区域
        //    double scrollOffset = scrollViewer.Offset.Y;
        //    double viewportHeight = scrollViewer.Viewport.Height;
        //    double viewportBottom = scrollOffset + viewportHeight;

        //    int lastVisibleIndex = -1;

        //    foreach (var child in virtualizingPanel.Children)
        //    {
        //        if (child is ListBoxItem listBoxItem)
        //        {
        //            // 获取容器相对于ScrollViewer的位置
        //            var transform = listBoxItem.TransformToVisual(scrollViewer);
        //            if (transform.HasValue)
        //            {
        //                var bounds = listBoxItem.Bounds;
        //                var topLeft = transform.Value.Transform(new Point(0, 0));
        //                var bottomRight = transform.Value.Transform(new Point(bounds.Width, bounds.Height));

        //                double itemTop = topLeft.Y;
        //                double itemBottom = bottomRight.Y;

        //                // 检查项是否完全在可视区域内
        //                // 可以调整判断条件：完全可见、部分可见、中心点可见等
        //                if (itemTop >= scrollOffset && itemBottom <= viewportBottom)
        //                {
        //                    // 完全可见
        //                    var index = listBox.ItemContainerGenerator.IndexFromContainer(listBoxItem);
        //                    if (index > lastVisibleIndex)
        //                    {
        //                        lastVisibleIndex = index;
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    return lastVisibleIndex;
        //}

        /// <summary>
        /// 获取虚拟列表可视区最后一条数据以及它相对可视区的一个偏移量
        /// </summary>
        /// <param name="listBox"></param>
        /// <returns></returns>
        public static (double, Control)  GetTrueVisibleLastContainers(this ListBox listBox)
        {
            var scrollViewer = listBox.FindDescendantOfType<ScrollViewer>();
            if (scrollViewer == null) return (0, null);
            //var jeight = scrollViewer.Extent.Height;
            //// 获取当前视口区域
            
            var viewport = new Rect(
                scrollViewer.Offset.X,
                scrollViewer.Offset.Y,
                scrollViewer.Viewport.Width,
                scrollViewer.Viewport.Height
            );
   

            // 获取所有已实现的容器
            var allContainers = listBox.GetRealizedContainers()
                .Select(c => c as Control)
                .Where(c => c != null)
                .ToList();
            // 双重过滤：
            // 1. 检查控件是否真正连接到可视树
            // 2. 检查控件的边界是否与视口相交
            var visibleContainers = new List<Control>();

            foreach (var container in allContainers)
            {
                // 条件1：必须在可视树中（排除池中游离的容器）
                if (container.GetPresentationSource == null) continue;

                // 条件2：必须有效可见（排除折叠或隐藏的）
                if (!container.IsEffectivelyVisible) continue;

                // 条件3：计算相对于ListBox的边界
                var bounds = container.Bounds;
            
                var transform = container.TransformToVisual(listBox);
                if (transform == null) continue;

                var boundsInListBox = bounds.TransformToAABB(transform.Value);

                // 条件4：与视口有交集（真正在屏幕上）
                if (viewport.Intersects(container.Bounds))
                {
                    visibleContainers.Add(container);
                }
            }

            // 按垂直位置排序
            var lastContainer= visibleContainers
                .OrderBy(c => c.Bounds.Top)
                .LastOrDefault();

            var offseY = viewport.Bottom - lastContainer.Bounds.Bottom;
            return (offseY,lastContainer);

        }
        /// <summary>
        /// 获取listbox虚拟列表可视区域
        /// </summary>
        /// <param name="listBox"></param>
        /// <returns></returns>
        public static List<ContentPresenter> GetVirtualItems(this ListBox listBox)
        {

    
            var items= listBox.GetSelfAndVisualDescendants().Where(x => x != null && x.GetType() == typeof(ContentPresenter))
                    .Select(x => x as ContentPresenter).Where(f => f.Content != null && f.Content is MessageViewModel)
                   .ToList();

            return items;

        }
       
        /// <summary>
        /// 获取滚动条
        /// </summary>
        /// <param name="listBox"></param>
        /// <returns></returns>
        public static ScrollViewer GetScrollViewer(this ListBox listBox)
        {
     
            var scrollViewer = listBox.FindDescendantOfType<ScrollViewer>();
            return scrollViewer;
        }

        /// <summary>
        /// 获取视觉树
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="scrollViewer"></param>
        /// <returns></returns>
        public static List<T> GetVirtualItems<T>(this ScrollViewer  scrollViewer)
        {

            var items = scrollViewer.GetVisualDescendants().Where(x => x != null && x.GetType() == typeof(ContentPresenter))
                    .Select(x => x as ContentPresenter).Where(f => f.Content != null && f.Content is T)
                    .Select(x => (T)x.DataContext).ToList();
            return items;
        }

        /// <summary>
        /// 获取滚动条对应的视觉树
        /// </summary>
        /// <param name="scrollViewer"></param>
        /// <returns></returns>
        public static List<ContentPresenter> GetVirtualItems(this ScrollViewer scrollViewer)
        {

            var count = scrollViewer.GetVisualDescendants().Count();
            Console.WriteLine($"虚拟容器数量{count}");
     var items = scrollViewer.GetVisualDescendants().Where(x => x != null && x.GetType() == typeof(ContentPresenter))
                    .Select(x => x as ContentPresenter).Where(f => f.Content != null && f.Content is MessageViewModel)
                   .ToList();
            return items;
        }
    }

}
