using IM.Core.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Helper
{
    public static class DowloadImageHelper
    {
        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(5); // 允许5个并发
        private static object lockObj=new object();
        private static HttpClient _httpClient;
         static DowloadImageHelper() {
            lock (lockObj)
            {
                _httpClient = new HttpClient();
                _httpClient.BaseAddress = new Uri(AppSettings.IM_ServerClient.BaseAddress);
            }
           
        }
        public static async Task<bool> DowloadImageAsync(string localPath,string serverPath, CancellationToken cancellationToken=default(CancellationToken))
        {
            try
            {
              
                await _semaphore.WaitAsync(); // 等待信号量
                var response = await _httpClient.GetAsync($"Files/Query/{serverPath}");
                response.EnsureSuccessStatusCode();
                var imageBytes = await response.Content.ReadAsByteArrayAsync();
                // 4. 保存到文件系统
                await File.WriteAllBytesAsync(localPath, imageBytes, cancellationToken);
                return true;
            }
            catch (Exception ex) {
                return false;
            }
            finally
            {
                _semaphore.Release(); // 释放信号量
            }

        }
    }
}
