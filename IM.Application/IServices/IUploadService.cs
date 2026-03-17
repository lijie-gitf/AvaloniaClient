using IM.Application.Dto;
using IM.Application.Inputs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.IServices
{
    public interface IUploadService
    {
        Task<UploadImageDto> UploadImageAsync(UploadImageInput input);
    }
}
