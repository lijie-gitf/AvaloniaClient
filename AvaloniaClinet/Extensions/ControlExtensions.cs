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

        public static List<Control> GetTrueVisibleContainers(this ListBox listBox)
        {
            var scrollViewer = listBox.FindDescendantOfType<ScrollViewer>();
            if (scrollViewer == null) return new List<Control>();
            //var jeight = scrollViewer.Extent.Height;
            //// 获取当前视口区域
            //var viewport = new Rect(
            //    scrollViewer.Offset.X,
            //    scrollViewer.Offset.Y,
            //    scrollViewer.Viewport.Width,
            //    scrollViewer.Viewport.Height
            //);
         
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
                if (container.GetVisualRoot == null) continue;

                // 条件2：必须有效可见（排除折叠或隐藏的）
                if (!container.IsEffectivelyVisible) continue;

                // 条件3：计算相对于ListBox的边界
                //var bounds = container.Bounds;
            
                var transform = container.TransformToVisual(listBox);
                if (transform == null) continue;

                //var boundsInListBox = bounds.TransformToAABB(transform.Value);

                // 条件4：与视口有交集（真正在屏幕上）
                //if (viewport.Intersects(boundsInListBox))
                //{
                    visibleContainers.Add(container);
                //}
            }

            // 按垂直位置排序
            return visibleContainers
                .OrderBy(c => c.Bounds.Top)
                .ToList();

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
