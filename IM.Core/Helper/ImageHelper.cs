using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.ImageOptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Helper
{
    public static class ImageHelper
    {
        public static async Task<(bool, byte[])> CompressImageAsync(Stream imageStream, string targetFormat = ".jpeg", int quality = 80, int maxWidth = 1280, long thresholdInBytes = 1048576)
        {

            // 1. 将输入流完整复制到一个可查找的 MemoryStream 中，以便获取长度和多次读取
            var memoryStream = new MemoryStream();
            await imageStream.CopyToAsync(memoryStream);
            memoryStream.Position = 0; // 重置位置，准备读取

            // 2. 判断原始图片大小是否超过阈值
            if (memoryStream.Length <= thresholdInBytes)
            {
                // 图片本身小于等于阈值，直接返回原始字节
                return (false, null);
            }

            // 3. 超过阈值，执行压缩
            // 从 memoryStream 加载图片（此时流已支持查找，Image.Load 可以正常工作）
            using var image = await Task.Run(() => Image.Load(memoryStream));

            // 4. 智能调整尺寸 (保持宽高比)
            if (image.Width > maxWidth)
            {
                var newHeight = (int)((double)maxWidth / image.Width * image.Height);
                image.Resize(maxWidth, newHeight);
            }

            // 5. 准备压缩选项
            ImageOptionsBase options = GetOptions(targetFormat, quality);

            // 6. 保存压缩后的图片到新的内存流
            using var outputStream = new MemoryStream();
            await Task.Run(() => image.Save(outputStream, options));
            return (true, outputStream.ToArray());
        }
        private static ImageOptionsBase GetOptions(string format, int quality)
        {
            return format.ToLower() switch
            {
                ".jpeg" or ".jpg" => new JpegOptions
                {
                    Quality = quality,
                    CompressionType = JpegCompressionMode.Progressive
                },
                ".png" => new PngOptions
                {
                    CompressionLevel = 9
                },
                ".webp" => new WebPOptions
                {
                    Quality = quality,
                    Lossless = false
                },
                _ => throw new NotSupportedException($"格式 {format} 不支持。")
            };
        }
    }
}
