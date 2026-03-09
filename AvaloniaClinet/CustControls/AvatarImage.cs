using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using AvaloniaClinet.Common;
using AvaloniaClinet.CustControls;
using IM.Application.Events;
using IM.Core.Helper;
using IM.Shared.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace AvaloniaClinet.CustControls
{
    public class AvatarImage : Image
    {
        private bool _isInitialized = false;
        private CancellationTokenSource _cts;
        // 依赖属性：图片URL

        public static readonly StyledProperty<string> ImageUrlProperty =
   AvaloniaProperty.Register<AvatarImage, string>(nameof(ImageUrl), "",defaultBindingMode: BindingMode.TwoWay);

        // 依赖属性：服务器图片URL
 


        public static readonly StyledProperty<string> DowloadUrlProperty =
   AvaloniaProperty.Register<AvatarImage, string>(nameof(DowloadUrl), "");

        // 依赖属性：加载状态


        public static readonly StyledProperty<ImageLoadStatus> LoadStatusProperty =
AvaloniaProperty.Register<AvatarImage, ImageLoadStatus>(nameof(LoadStatus), ImageLoadStatus.Pending);

        // 依赖属性：默认头像


        public static readonly StyledProperty<string> DefaultAvatarProperty =
AvaloniaProperty.Register<AvatarImage, string>(nameof(DefaultAvatar), "");


        // 🔥 新增：加载完成命令
        public static readonly StyledProperty<ICommand> LoadedCommandProperty =
            AvaloniaProperty.Register<AvatarImage, ICommand>(nameof(LoadedCommand));

        // 🔥 新增：加载失败命令
        public static readonly StyledProperty<ICommand> FailedCommandProperty =
            AvaloniaProperty.Register<AvatarImage, ICommand>(nameof(FailedCommand));

        // 🔥 新增：命令参数
        public static readonly StyledProperty<object> CommandParameterProperty =
            AvaloniaProperty.Register<AvatarImage, object>(nameof(CommandParameter));
        protected override Type StyleKeyOverride => typeof(Image);


        private readonly string _cacheFolder;
        public AvatarImage()
        {



            _cacheFolder = Path.Combine(StorageManagement.StoragePathBase,"Avatar");
            if (!Directory.Exists(_cacheFolder))
            {
                Directory.CreateDirectory(_cacheFolder);
            }

            this.DetachedFromVisualTree += OnDetachedFromVisualTree;
            this.AttachedToVisualTree += OnAttachedToVisualTree;
        }

        public string ImageUrl
        {
            get => GetValue(ImageUrlProperty);
            set => SetValue(ImageUrlProperty, value);
        }

        public string DowloadUrl
        {
            get => GetValue(DowloadUrlProperty);
            set => SetValue(DowloadUrlProperty, value);
        }
        public ImageLoadStatus LoadStatus
        {
            get => GetValue(LoadStatusProperty);
            private set => SetValue(LoadStatusProperty, value);
        }

        public string DefaultAvatar
        {
            get => GetValue(DefaultAvatarProperty);
            set => SetValue(DefaultAvatarProperty, value);
        }

        // 🔥 新增：加载完成命令
        public ICommand LoadedCommand
        {
            get => GetValue(LoadedCommandProperty);
            set => SetValue(LoadedCommandProperty, value);
        }

        // 🔥 新增：加载失败命令
        public ICommand FailedCommand
        {
            get => GetValue(FailedCommandProperty);
            set => SetValue(FailedCommandProperty, value);
        }

        // 🔥 新增：命令参数
        public object CommandParameter
        {
            get => GetValue(CommandParameterProperty);
            set => SetValue(CommandParameterProperty, value);
        }
        protected override void OnInitialized()
        {
            base.OnInitialized();
            _isInitialized = true;
            // 🔥 关键：控件完全初始化后才处理待处理的URL
            // 监听Source变化，释放旧资源
            SourceProperty.Changed.AddClassHandler<AvatarImage>((image, e) =>
        {
            if (e.OldValue is Bitmap oldBitmap && oldBitmap is IDisposable disposable)
            {
                disposable.Dispose();
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 释放旧Bitmap");
            }
        });

            // 监听ImageUrl变化
            this.GetObservable(ImageUrlProperty).Subscribe(async url =>
            {
                await LoadImageAsync(url);
            });
        }
        private async Task LoadImageAsync(string url)
        {
            try
            {

                if (!_isInitialized)
                {
                    return;
                }
                _cts?.Cancel();
                _cts = new CancellationTokenSource();
                LoadStatus = ImageLoadStatus.Loading;

                // 1. 如果URL和服务器地址都为空，显示默认头像
                if (string.IsNullOrEmpty(url) && string.IsNullOrEmpty(DowloadUrl))
                {
                    if (!string.IsNullOrEmpty(DefaultAvatar))
                    {
                        Source = new Bitmap(AssetLoader.Open(new Uri(DefaultAvatar)));
                    }
                       
                    LoadStatus = ImageLoadStatus.CompletedWithDefault;

                    return;
                }

                if (string.IsNullOrEmpty(url))//图片本地没有，但是有下载地址
                {
                    if (!string.IsNullOrEmpty(DefaultAvatar))
                    {
                        Source = new Bitmap(AssetLoader.Open(new Uri(DefaultAvatar)));
                    }

                    LoadStatus = ImageLoadStatus.CompletedWithDefault;
                    var cachePath = GetCachePath();//设置一个临时地址
                    // 下载图片
                    await DownloadImageAsync(DowloadUrl, cachePath,_cts);
                }
                else {
                    if (File.Exists(url))//如果本地有缓存
                    {
                        Source = new Bitmap(url);//直接使用本地图片
                    }
                    else {
                        //如果没有暂时使用默认图片，接着下载图片
                        if (!string.IsNullOrEmpty(DefaultAvatar))
                        {
                            Source = new Bitmap(AssetLoader.Open(new Uri(DefaultAvatar)));
                        }

                        LoadStatus = ImageLoadStatus.CompletedWithDefault;

                        var cachePath = GetCachePath();//设置一个临时地址
                        await DownloadImageAsync(DowloadUrl, cachePath, _cts);

                    }
                }
                  
            }
            catch (Exception ex)
            {
                // 加载失败，使用默认头像
                if (!string.IsNullOrEmpty(DefaultAvatar))
                {
                    Source = new Bitmap(AssetLoader.Open(new Uri(DefaultAvatar)));
                }
                
                LoadStatus = ImageLoadStatus.Failed;

                // 🔥 执行加载失败命令
                ExecuteFailedCommand(url, ex.Message);

                // 🔥 也尝试执行加载完成命令（带失败标志）
                ExecuteLoadedCommand(false, $"加载失败: {ex.Message}", url);
            }
        }

        private async Task LoadFromCacheAsync(string cachePath, string url)
        {
            await Task.Run(() =>
            {
               
                var bitmap = new Bitmap(cachePath);
                Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                {
                    Source = bitmap;
                    LoadStatus = ImageLoadStatus.Loaded;

                    // 🔥 执行加载完成命令
                    ExecuteLoadedCommand(true, "从缓存加载", url, cachePath);
                });
            });
        }

        private async Task DownloadImageAsync(string dowloadUrl, string cachePath, CancellationTokenSource tokenSource)
        {
            var bl = await DowloadImageHelper.DowloadImageAsync(cachePath, dowloadUrl,tokenSource.Token);
            tokenSource.Cancel();
            if (bl)
            {
                ImageUrl = cachePath;
                await LoadFromCacheAsync(cachePath, dowloadUrl);
            }
   
        }

        private string GetCachePath()
        {

            //var hash = url.GetHashCode().ToString("X8");
            return Path.Combine(_cacheFolder, $"{Guid.NewGuid().ToString()}.png");
            //return url;
        }

        // 🔥 新增：执行加载完成命令
        private void ExecuteLoadedCommand(bool success, string message, string url, string localPath = null)
        {
            if (LoadedCommand?.CanExecute(CommandParameter) == true)
            {
                // 创建命令参数
                var parameter = new ImageLoadedCommandParameter
                {
                    Success = success,
                    Message = message,
                    ImageUrl = url ?? this.ImageUrl,
                    LocalPath = localPath,
                    LoadStatus = this.LoadStatus,
                    CommandParameter = this.CommandParameter  // 透传原始命令参数
                };

                LoadedCommand.Execute(parameter);
            }
        }

        // 🔥 新增：执行加载失败命令
        private void ExecuteFailedCommand(string url, string errorMessage)
        {
            if (FailedCommand?.CanExecute(CommandParameter) == true)
            {
                var parameter = new ImageFailedCommandParameter
                {
                    ImageUrl = url,
                    ErrorMessage = errorMessage,
                    CommandParameter = this.CommandParameter
                };

                FailedCommand.Execute(parameter);
            }
        }
        private void OnDetachedFromVisualTree(object sender, VisualTreeAttachmentEventArgs e)
        {
            Console.WriteLine("控件移出可视区域");
          

            // 🔥 关键：移出可视区域时立即释放Source
            ReleaseSource();
            
        }
        private void ReleaseSource()
        {
            if (Source is IDisposable disposable)
            {
                disposable.Dispose();
                Source = null;
                Console.WriteLine("控件移出可视区域，释放Source");
            }
            this.DetachedFromVisualTree -= OnDetachedFromVisualTree;
            this.AttachedToVisualTree -= OnAttachedToVisualTree;
        }

        private void OnAttachedToVisualTree(object sender, VisualTreeAttachmentEventArgs e)
        {
            Console.WriteLine("控件进入可视区域");


            // 重新加载图片（如果有URL且没有Source）
            if (!string.IsNullOrEmpty(ImageUrl) && Source == null)
            {
                _ = LoadImageAsync(ImageUrl);
            }
        }
    }


}
public class ImageLoadedCommandParameter
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public string ImageUrl { get; set; }
    public string LocalPath { get; set; }
    public ImageLoadStatus LoadStatus { get; set; }
    public object CommandParameter { get; set; }  // 原始命令参数
}

public class ImageFailedCommandParameter
{
    public string ImageUrl { get; set; }
    public string ErrorMessage { get; set; }
    public object CommandParameter { get; set; }
}
