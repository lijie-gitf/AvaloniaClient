using Avalonia.Media.Imaging;
using Avalonia.Platform;
using AvaloniaClinet.Manager;
using IM.Application.IManager;
using IM.Application.IServices;
using Prism.Navigation.Regions;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public class AvatarEditingViewModel : ViewModelBase, INavigationAware
    {
        public ReactiveCommand<Unit, Unit> PlusScaleFactor { get; }

        public ReactiveCommand<Unit,Unit> ReduceScaleFactor { get; }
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

        private double _scaleFactor=1; // 默认缩放系数为1，即原始大小
        public double ScaleFactor
        {
            get => _scaleFactor;

            set {
                if (_scaleFactor != value)
                {
                    this.RaiseAndSetIfChanged(ref _scaleFactor, value);
                    ClampPosition();

                }
          
            } 
          
        }
        private double _offsetX;
        private double _offsetY;

        public double OffsetX
        {
            get => _offsetX;
            set => this.RaiseAndSetIfChanged(ref _offsetX, value);
        }

        public double OffsetY
        {
            get => _offsetY;
            set => this.RaiseAndSetIfChanged(ref _offsetY, value);
        }


        private readonly IUserAccountService _userAccountService;

        private readonly IUserManager _userManager;

        private readonly ILocalService _localUserService;

        public AvatarEditingViewModel(IUserAccountService userAccountService, IUserManager userManager, ILocalService localUserService)
        {
            PlusScaleFactor = ReactiveCommand.Create(() =>
            {
                if (ScaleFactor < 10)
                {
                    ScaleFactor += 0.5;
                }
            });
            ReduceScaleFactor = ReactiveCommand.Create(() =>
            {
                if (ScaleFactor > 1)
                {
                    ScaleFactor -= 0.5;
                }
            });
            _userAccountService= userAccountService;
            _userManager= userManager;
            _localUserService = localUserService;
        }

        public async Task UploadAvatarAsync(string avatarPath)
        {
            if (File.Exists(avatarPath))
            {
                var imageBytes = File.ReadAllBytes(avatarPath);
                string base64String = Convert.ToBase64String(imageBytes);
                var result=await _userAccountService.UploadAvatarAsync(_userManager.UserInfo.UserId,new IM.Application.Inputs.UploadAvatarInput { 
                 Base64=base64String
                });
               await _localUserService.UpdateAvatarAsync(_userManager.UserInfo.UserId,avatarPath,result.AvatarUrl);
               _userManager.UserInfo.AvatarLocalPath = avatarPath;
            }
          
        }
        // 在拖动事件处理方法中调用此函数更新位置
        public void MoveImage(double deltaX, double deltaY)
        {
            // 视觉尺寸 = 布局尺寸 × 缩放系数
            double visualWidth = ImageRenderedWidth* ScaleFactor;
            double visualHeight = ImageRenderedHeight* ScaleFactor;
            double canvasMinusVisual = CanvasWidth - visualWidth;
            double newLeft = ImageLeft+ deltaX;
            double newTop = ImageTop + deltaY;

      
            double minLeft = Math.Min(0, CanvasWidth - visualWidth);
            double maxLeft = Math.Max(0, CanvasWidth - visualWidth);
            ImageLeft = Math.Max(minLeft, Math.Min(maxLeft, newLeft));


            // 上下边界限制
            double minTop = Math.Min(0, CanvasHeight - visualHeight);
            double maxTop = Math.Max(0, CanvasHeight - visualHeight);
            ImageTop = Math.Max(minTop, Math.Min(maxTop, newTop));
            //Console.WriteLine($"deltaX:{deltaX}");
            //Console.WriteLine($"ScaleFactor={ScaleFactor}, RenderedWidth={ImageRenderedWidth}, visualWidth={visualWidth}, canvasMinusVisual={canvasMinusVisual}, minLeft={minLeft}, maxLeft={maxLeft}，ImageLeft={ImageLeft}");
        }
        private void ClampPosition()
        {
            double visualWidth = ImageRenderedWidth * ScaleFactor;
            double visualHeight = ImageRenderedHeight * ScaleFactor;

            double minLeft = Math.Min(0, CanvasWidth - visualWidth);
            double maxLeft = Math.Max(0, CanvasWidth - visualWidth);

            ImageLeft = Math.Max(minLeft, Math.Min(maxLeft, ImageLeft));

            double minTop = Math.Min(0, CanvasHeight - visualHeight);
            double maxTop = Math.Max(0, CanvasHeight - visualHeight);
            ImageTop = Math.Max(minTop, Math.Min(maxTop, ImageTop));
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
            if (!string.IsNullOrEmpty(avatarUrl) && File.Exists(avatarUrl))
            {
                Avatar = new Bitmap(avatarUrl);
                if (Avatar != null)
                {
                    if (Avatar.PixelSize.Width < Avatar.PixelSize.Height)
                    {
                        ImageDisplayWidth = 200;
                        ImageDisplayHeight = double.NaN;
                    }
                    else
                    {
                        ImageDisplayHeight = 200;
                        ImageDisplayWidth = double.NaN;
                    }
                }
            }
            else
            {
                Avatar = new Bitmap(AssetLoader.Open(new Uri("avares://AvaloniaClinet/Assets/images/defatAvatar.png")));
                if (Avatar != null)
                {
                    if (Avatar.PixelSize.Width < Avatar.PixelSize.Height)
                    {
                        ImageDisplayWidth = 200;
                        ImageDisplayHeight = double.NaN;
                    }
                    else
                    {
                        ImageDisplayHeight = 200;
                        ImageDisplayWidth = double.NaN;
                    }
                }
            }
           
            
        }
    }
}
