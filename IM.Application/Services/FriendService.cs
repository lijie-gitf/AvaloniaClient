using IM.Application.Dto;
using IM.Application.Inputs;
using IM.Application.IServices;
using IM.Application.Result;
using IM.Core.Protobuf;
using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Services
{
    /// <summary>
    /// 好友
    /// </summary>
    public class FriendService : IFriendService
    {
        private readonly HttpClient _httpClient;
        public FriendService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("IM_ServerClient");
        }

        public async Task<ApplyFriendDto> ApplyFriendAsync(ApplyFriendInput input)
        {
            ApplyFriendDto dto = new ApplyFriendDto();
            var requestId = Guid.NewGuid().ToString();
            input.RequestId= requestId;
            var resp =await _httpClient.PostAsJsonAsync<ApplyFriendInput>("Friend/ApplyFriend", input);

            if (resp.StatusCode != HttpStatusCode.OK)
            {
                return default(ApplyFriendDto);
            }

            var result = await resp.Content.ReadFromJsonAsync<ApiResult<ApplyFriendDto>>();
         
            return result.Data;
        }

        /// <summary>
        /// 好友申请已读
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        public async Task<bool> ApplyFriendReadAsync(string requestId)
        {
            var resp = await _httpClient.GetAsync($"Friend/ApplyFriendRead/{requestId}");

            if (resp.StatusCode != HttpStatusCode.OK)
            {
                return default(bool);
            }

            var result = await resp.Content.ReadFromJsonAsync<ApiResult<bool>>();

            return result.Data;
        }
        /// <summary>
        /// 回复好友请求
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<bool> ReplyFriendAsync(ReplyFriendInput input)
        {
            var resp =await _httpClient.PutAsJsonAsync<ReplyFriendInput>("Friend/ReplyFriend", input);
            if (resp.StatusCode != HttpStatusCode.OK)
            {
                return default(bool);
            }

            var result = await resp.Content.ReadFromJsonAsync<ApiResult<bool>>();

            return result.Data;
        }
    }
}
