using Dm;
using IM.Application.Dto;
using IM.Application.IManager;
using IM.Application.Inputs;
using IM.Application.IServices;
using IM.Application.Result;
using IM.Core.Config;
using IM.Core.Helper;
using IM.Core.MessageOperate.Handler;
using IM.Core.Protobuf;
using IM.Model.Entity;
using IM.Sqlsugar.Db;
using IMChat;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace IM.Application.Services
{
    /// <summary>
    /// 用户账号登录处理
    /// </summary>
    public class UserAccountService : IUserAccountService
    {
        private readonly IContainerProvider _containerProvider;
        private readonly IEventAggregator _eventAggregator;
        private readonly IMessageHelper _messageHelper;
        private readonly IUserManager _userManager;
        private readonly HttpClient _httpClient;



        // 用于存储所有的消息处理器
        private List<IMessageHandler>? handlers;
        public UserAccountService(IContainerProvider containerProvider,
            IEventAggregator eventAggregator, IMessageHelper messageHelper,
             IUserManager userManager,
            IHttpClientFactory httpClientFactory)
        {
            _containerProvider = containerProvider;
            _eventAggregator = eventAggregator;
            _messageHelper = messageHelper;
            _userManager = userManager;
        
            _httpClient = httpClientFactory.CreateClient("IM_ServerClient");

        }
        public async Task<UserInfoDto> GetLoginAccountAsync(LoginInput input)
        {
            var logRequest = ImPacketBuilder.BuildLoginRequest(input.UserAccount,input.Password);
            var resp = await _messageHelper.SendMessageWithResponse<LoginResponse>(logRequest);
            if (!resp.Success)
            {
                return default(UserInfoDto);
            }
            RegisterEvent(_eventAggregator);//登录成功后，开启对消息的监听
            return new UserInfoDto { UserId =long.Parse(resp.UserId) };


        }

        public async Task<UserRegisterDto> UserRegisterAsync(UserRegisterInput input)
        {
            //var json = JsonSerializer.Serialize(input);
            //var content = new StringContent(json, Encoding.UTF8, "application/json");
            //var resp=await _httpClient.PostAsync("UserAccount/UserRegister",content);
            var resp = await _httpClient.PostAsJsonAsync<UserRegisterInput>("UserAccount/UserRegister", input);
            if (resp.StatusCode != HttpStatusCode.OK)
            {
                return new UserRegisterDto
                {
                    IsSuccess = false,
                    Message = "注册失败，服务器异常"
                };
            }
            var json = await resp.Content.ReadAsStringAsync();
            var result = await resp.Content.ReadFromJsonAsync<ApiResult<UserRegisterDto>>();
            return result.Data;
        }

        /// <summary>
        /// 搜索用户
        /// </summary>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public async Task<List<UserInfoDto>> SeachUserInfoAsync(string keyword)
        {
            var resp=await _httpClient.GetAsync($"UserAccount/Search/{_userManager.UserInfo.UserId}/{keyword}");
            if (resp.StatusCode != HttpStatusCode.OK)
            {
                return null;
            }
            var result = await resp.Content.ReadFromJsonAsync<ApiResult<List<UserInfoDto>>>();
            if (result.Data != null)
            {
                foreach (var item in result.Data)
                {
                    item.AvatarUrl = $"{AppSettings.IM_ServerClient.BaseAddress}Files/Query/{item.AvatarUrl}";
                }
            }
            return result.Data;
        }

        private void RegisterEvent(IEventAggregator eventAggregator)
        {
            handlers = _containerProvider.Resolve<IEnumerable<IMessageHandler>>().ToList();
            foreach (var handler in handlers)
                handler.RegisterEvent(eventAggregator);
        }
        /// <summary>
        /// 上传头像
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<UploadAvatarDto> UploadAvatarAsync(long userId,UploadAvatarInput input)
        {
            var resp = await _httpClient.PostAsJsonAsync<UploadAvatarInput>($"UserAccount/UploadAvatar/{userId}",input);
            if (resp.StatusCode != HttpStatusCode.OK)
            {
                return null;
            }
            var result = await resp.Content.ReadFromJsonAsync<ApiResult<UploadAvatarDto>>();
            return result.Data;
        }

        /// <summary>
        /// 编辑用户信息
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateUserInfoAsync(long userId, UserInfoIntput intput)
        {
            var resp = await _httpClient.PutAsJsonAsync<UserInfoIntput>($"UserAccount/Update/{userId}", intput);
            if (resp.StatusCode != HttpStatusCode.OK)
            {
                return false;
            }
            var result = await resp.Content.ReadFromJsonAsync<ApiResult<bool>>();
            return result.Data;
        }

        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<UserInfoDto> GetUserByIdAsync(long userId)
        {
            var resp = await _httpClient.GetAsync($"UserAccount/Get/{userId}");
            if (resp.StatusCode != HttpStatusCode.OK)
            {
                return default(UserInfoDto);
            }
            var result = await resp.Content.ReadFromJsonAsync<ApiResult<UserInfoDto>>();
            return result.Data;
        }


 
    }
}
