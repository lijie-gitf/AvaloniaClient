using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet
{
    public class BoolToImageConverter:IValueConverter
    { // 方法1：通过属性设置图片
        public string? NormalImage { get; set; }
        public string? SelectedImage { get; set; }

        // 方法2：通过参数传递图片路径（格式："normal.png|selected.png"）
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // 确定使用哪个图片路径
            string? normalPath = NormalImage;
            string? selectedPath = SelectedImage;

            // 如果通过 parameter 传递了图片路径
            if (parameter is string paramString)
            {
                var paths = paramString.Split('|');
                if (paths.Length >= 2)
                {
                    normalPath = paths[0];
                    selectedPath = paths[1];
                }
            }

            if (value is bool isSelected)
            {
                var imagePath = isSelected ? selectedPath : normalPath;

                if (!string.IsNullOrEmpty(imagePath))
                {
                    try
                    {
                        // 判断是否是资源路径
                        if (imagePath.StartsWith("avares://"))
                        {
                            return new Bitmap(AssetLoader.Open(new Uri(imagePath)));
                        }
                        else
                        {
                            // 本地文件路径
                            return new Bitmap(imagePath);
                        }
                    }
                    catch (Exception ex)
                    {
                        // 记录错误或返回默认值
                        System.Diagnostics.Debug.WriteLine($"加载图片失败: {ex.Message}");
                        return null;
                    }
                }
            }

            return null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
