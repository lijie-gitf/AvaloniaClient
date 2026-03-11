using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.VisualTree;
using AvaloniaClinet.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
