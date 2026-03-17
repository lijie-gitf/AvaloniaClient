using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Inputs
{
    /// <summary>
    /// 上传图片参数
    /// </summary>
    public class UploadImageInput
    {
        /// <summary>
        /// 源文件路径
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// 是否压缩
        /// </summary>
        public bool IsCompress { get; set; }


        /// <summary>
        /// 压缩文件路径
        /// </summary>
        public string ThumbnailPath { get; set; }
    }
}
