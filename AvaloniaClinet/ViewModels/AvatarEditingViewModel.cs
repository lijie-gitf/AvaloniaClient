using Avalonia.Media.Imaging;
using Prism.Navigation.Regions;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public class AvatarEditingViewModel : ViewModelBase, INavigationAware
    {
        /// <summary>
        /// 头像路径
        /// </summary>
        private Bitmap _avatar;
        public Bitmap Avatar
        {
            get => _avatar;
            set => this.RaiseAndSetIfChanged(ref _avatar, value);
        }

        private const double CanvasWidth = 200;
        private const double CanvasHeight = 200;


        private double _imageDisplayWidth;// 图片显示宽度

        public double ImageDisplayWidth
        {
            get => _imageDisplayWidth;
            set => this.RaiseAndSetIfChanged(ref _imageDisplayWidth, value);
        }   

        private  double _imageDisplayHeight;  // 图片显示高度
        public double ImageDisplayHeight
        {
            get => _imageDisplayHeight;
            set => this.RaiseAndSetIfChanged(ref _imageDisplayHeight, value);
        }

        private double _imageLeft;
        public double ImageLeft
        {
            get => _imageLeft;
            set => this.RaiseAndSetIfChanged(ref _imageLeft, value);
        }
        private double _imageTop;
        public double ImageTop
        {
            get => _imageTop;
            set => this.RaiseAndSetIfChanged(ref _imageTop, value);
        }

        private double _imageRenderedWidth;
        public double ImageRenderedWidth
        {
            get => _imageRenderedWidth;
            set => this.RaiseAndSetIfChanged(ref _imageRenderedWidth, value);
        }

        private double _imageRenderedHeight;
        public double ImageRenderedHeight
        {
            get => _imageRenderedHeight;
            set => this.RaiseAndSetIfChanged(ref _imageRenderedHeight, value);
        }

        // 在拖动事件处理方法中调用此函数更新位置
        public void MoveImage(double deltaX, double deltaY)
        {
            // 假设这些值来自 ViewModel 或从 UI 元素获取

            double imageWidth = ImageRenderedWidth;
            double imageHeight = ImageRenderedHeight;

            double newLeft = ImageLeft + deltaX;
            double newTop = ImageTop + deltaY;

            // 左右边界限制
            double minLeft = Math.Min(0, CanvasWidth - imageWidth);
            double maxLeft = Math.Max(0, CanvasWidth - imageWidth);
            ImageLeft = Math.Max(minLeft, Math.Min(maxLeft, newLeft));

            // 上下边界限制
            double minTop = Math.Min(0, CanvasHeight - imageHeight);
            double maxTop = Math.Max(0, CanvasHeight - imageHeight);
            ImageTop = Math.Max(minTop, Math.Min(maxTop, newTop));
        }


        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return false;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
           
        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            var  avatarUrl = navigationContext.Parameters.GetValue<string>("AvatarUrl");
             Avatar = new Bitmap(avatarUrl);
            if (Avatar != null)
            {
                if (Avatar.PixelSize.Width < Avatar.PixelSize.Height)
                {
                    ImageDisplayWidth = 200;
                    ImageDisplayHeight = double.NaN;
                }
                else {
                    ImageDisplayHeight = 200;
                    ImageDisplayWidth = double.NaN;
                }
            }
        }
    }
}
