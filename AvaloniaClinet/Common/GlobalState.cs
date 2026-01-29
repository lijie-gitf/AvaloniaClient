using Avalonia;
using Avalonia.Controls;
using AvaloniaClinet.ViewModels;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet
{
    public class GlobalState : ReactiveObject
    {
        public static GlobalState Instance { get; } = new();
        // 私有构造函数，防止外部实例化
        private GlobalState()
        {

        }
        #region 主视图

        private WindowState lastWindowStateBeforeMinimized;

        public WindowState LastWindowStateBeforeMinimized
        {
            get {
                return lastWindowStateBeforeMinimized;
            }
            set { lastWindowStateBeforeMinimized = value; }
        }
        public CornerRadius _mainViewBorderCornerRadius = new CornerRadius(10, 10, 10, 10);
        public CornerRadius MainViewBorderCornerRadius
        {
            get => _mainViewBorderCornerRadius;
            set => this.RaiseAndSetIfChanged(ref _mainViewBorderCornerRadius, value);
        }

        public CornerRadius _mainViewRightBorderCornerRadius = new CornerRadius(10, 0, 0, 10);
        public CornerRadius MainViewRightBorderCornerRadius
        {
            get => _mainViewRightBorderCornerRadius;
            set => this.RaiseAndSetIfChanged(ref _mainViewRightBorderCornerRadius, value);
        }

        public CornerRadius _topViewBorderCornerRadius = new CornerRadius(0, 10, 0, 0);
        public CornerRadius TopViewBorderCornerRadius
        {
            get => _topViewBorderCornerRadius;
            set => this.RaiseAndSetIfChanged(ref _topViewBorderCornerRadius, value);
        }
        #endregion

        #region
        /// <summary>
        /// 圆角设置，后续用转换器可能好些
        /// </summary>
        public CornerRadius _borderCornerRadius = new CornerRadius(10, 10, 10, 10);
        public CornerRadius BorderCornerRadius
        {
            get => _borderCornerRadius;
            set => this.RaiseAndSetIfChanged(ref _borderCornerRadius, value);
        }
        #endregion


        public static void UpdateMainViewBorderCornerRadius(WindowState windowState)
        {
            switch (windowState)
            {
                case WindowState.Maximized:

                    Instance.MainViewBorderCornerRadius = new CornerRadius(0, 0, 0, 0);
                    Instance.MainViewRightBorderCornerRadius = new CornerRadius(0, 0, 0, 0);
                    break;
                default:

                    Instance.MainViewBorderCornerRadius = new CornerRadius(10, 10, 10, 10);
                    Instance.MainViewRightBorderCornerRadius = new CornerRadius(10, 0, 0, 10);
                    break;
            }
        }
        //// INotifyPropertyChanged 实现
        //public event PropertyChangedEventHandler? PropertyChanged;
        //protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        //{
        //    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        //}
    }
}
