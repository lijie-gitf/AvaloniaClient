using Avalonia.Data.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet
{
    public class PathToFullPathConverter: IValueConverter
    {
        // 基础资源路径
        public string BasePath { get; set; } = "avares://AvaloniaClinet/Assets/";

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string fileName)
            {
                // 如果已经是完整路径，直接返回
                if (IsFullPath(fileName))
                    return fileName;

                // 获取文件类型（普通还是选中）
                string fileType = parameter as string ?? "normal";

                // 构建完整路径
                string extension = GetFileExtension(fileName);
                string nameWithoutExt = GetFileNameWithoutExtension(fileName);

                if (fileType == "selected")
                {
                    return $"{BasePath}images/{nameWithoutExt}-selected{extension}";
                }
                else
                {
                    return $"{BasePath}images/{nameWithoutExt}{extension}";
                }
            }

            return null;
        }

        private bool IsFullPath(string path)
        {
            return path.StartsWith("avares://") ||
                   path.StartsWith("http://") ||
                   path.StartsWith("https://") ||
                   System.IO.Path.IsPathRooted(path);
        }

        private string GetFileExtension(string fileName)
        {
            return System.IO.Path.GetExtension(fileName);
        }

        private string GetFileNameWithoutExtension(string fileName)
        {
            return System.IO.Path.GetFileNameWithoutExtension(fileName);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        // 方便使用的静态实例
        public static readonly PathToFullPathConverter Instance = new();
    }
}
