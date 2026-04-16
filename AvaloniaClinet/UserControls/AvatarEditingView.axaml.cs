using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using AvaloniaClinet.Common;
using AvaloniaClinet.ViewModels;
using Google.Protobuf.WellKnownTypes;
using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace AvaloniaClinet;

public partial class AvatarEditingView : UserControl
{
    public AvatarEditingView()
    {
        InitializeComponent();
    }

    private void OnDragDelta(object? sender, Avalonia.Input.VectorEventArgs e)
    {
        var viewModel = DataContext as AvatarEditingViewModel;
        if (viewModel != null)
        {

            viewModel.MoveImage(e.Vector.X, e.Vector.Y);
        }
    }
    private void OnImageSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (DataContext is AvatarEditingViewModel vm)
        {
            // 更新 ViewModel 中的实际显示尺寸

            vm.ImageRenderedWidth = e.NewSize.Width;
            vm.ImageRenderedHeight = e.NewSize.Height;
        }
    }

    private void slider_ValueChanged(object? sender, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e)
    {

        if (DataContext is AvatarEditingViewModel vm)
        {


            //vm.ImageRenderedHeight = vm.ImageRenderedHeight * e.NewValue;

        }
    }

    private async void UploadFile_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null)
            return;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "选择图片",
            AllowMultiple = false,
            FileTypeFilter = new[]
          {
                    new FilePickerFileType("图片文件")
                    {
                        Patterns = new[] { "*.jpg", "*.jpeg", "*.png", "*.gif", "*.bmp", "*.webp", "*.tiff" },
                        MimeTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/bmp", "image/webp", "image/tiff" }
                    }
                }
        });
        var count = files.Count;
        if (files != null && files.Count > 0)
        {
            if (DataContext is AvatarEditingViewModel vm)
            {
                // 更新 ViewModel 中的实际显示尺寸
                if (vm.Avatar != null)
                {
                    vm.Avatar.Dispose();
                    vm.Avatar = null;
                }
                await using var stream = await files[0].OpenReadAsync();
                vm.Avatar = new Avalonia.Media.Imaging.Bitmap(stream);
                if (vm.Avatar.PixelSize.Width < vm.Avatar.PixelSize.Height)
                {
                    vm.ImageDisplayWidth = 200;
                    vm.ImageDisplayHeight = double.NaN;
                }
                else
                {
                    vm.ImageDisplayHeight = 200;
                    vm.ImageDisplayWidth = double.NaN;
                }

            }
        }

    }

    public async void OnSave_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        ////// 获取 Canvas 的实际尺寸（应为 200x200）
        var pixelSize = new PixelSize((int)RootCanvas.Bounds.Width, (int)RootCanvas.Bounds.Height);
        var dpi = 96.0; // 通常使用 96 DPI
        
        using (var bitmap = new RenderTargetBitmap(pixelSize, new Vector(dpi, dpi)))
        {
         
            // 将 Canvas 渲染到 bitmap
            bitmap.Render(RootCanvas);
            var avatarPath = Path.Combine(StorageManagement.StoragePathBase, "Avatar");
            if (!Directory.Exists(avatarPath))
            { 
                Directory.CreateDirectory(avatarPath);
            }
            var fileName = $"avatar_{Guid.NewGuid()}.png";
            var fulePath = Path.Combine(avatarPath,fileName);
            // 保存为 PNG 文件
            using (var stream = File.OpenWrite(fulePath))
            {
                bitmap.Save(stream);
                
            }
            if (DataContext is AvatarEditingViewModel vm)
            {
               await vm.UploadAvatarAsync(fulePath);
            }

            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel is Window root)
            {
                root.Close(fulePath);
            }


          
        }

    }
  
}