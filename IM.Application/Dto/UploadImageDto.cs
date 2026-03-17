using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Dto
{
    public class UploadImageDto
    {
        /// <summary>
        /// 原图路径
        /// </summary>
        public string ImagePath { get; set; }

        /// <summary>
        /// 缩略图路径
        /// </summary>
        public string ThumbnailPath { get; set; }
    }
}
