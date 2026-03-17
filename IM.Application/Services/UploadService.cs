using IM.Application.Dto;
using IM.Application.Inputs;
using IM.Application.IServices;
using IM.Application.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Services
{
    public class UploadService: IUploadService
    {
        private readonly HttpClient _httpClient;
        public UploadService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("IM_ServerClient");
        }

        public async Task<UploadImageDto> UploadImageAsync(UploadImageInput input)
        {
            using var content = new MultipartFormDataContent();

            // 主文件流
            var fileStream = new FileStream(input.FilePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, true);
            var fileName = Path.GetFileName(input.FilePath);
            var fileContent = new StreamContent(fileStream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            fileContent.Headers.Add("IsThumbnail", "0");
            content.Add(fileContent, "file", fileName);

            // 自定义表单字段（正确添加名为 "IsThumbnail" 的字段，值为 "0"）
            //content.Add(new StringContent("0"), "IsThumbnail");

            if (input.IsCompress)
            {
                // 缩略图流（注意：使用独立的流）
                var thumbnailStream = new FileStream(input.ThumbnailPath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, true);
                var thumbnailFileName = Path.GetFileName(input.ThumbnailPath);
                var thumbnailContent = new StreamContent(thumbnailStream);
                thumbnailContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
                thumbnailContent.Headers.Add("IsThumbnail", "1");
                content.Add(thumbnailContent, "file", thumbnailFileName);
            }

            var response = await _httpClient.PostAsync("Files/Upload/Image", content);


            if (response.StatusCode != HttpStatusCode.OK)
            {
                return default(UploadImageDto);
            }

            var result = await response.Content.ReadFromJsonAsync<ApiResult<UploadImageDto>>();

            return result.Data;
        }
    }
}
