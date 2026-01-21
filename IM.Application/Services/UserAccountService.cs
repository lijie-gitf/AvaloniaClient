using IM.Application.Dto;
using IM.Application.Inputs;
using IM.Application.IServices;
using IM.Core.MessageOperate.Handler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
        public UserAccountService(IContainerProvider containerProvider, IEventAggregator eventAggregator)
        {
            _containerProvider=containerProvider;
            _eventAggregator=eventAggregator;
        }
        public Task<UserInfoDto> GetLoginAccountAsync(LoginInput input)
        {
            if (input.Password == "123456")
            {
                RegisterEvent(_eventAggregator);//登录成功后，开启对消息的监听
                return Task.FromResult(new UserInfoDto {UserId=1,UserName="张三"});
            }
            return Task.FromResult(default(UserInfoDto));
        }

        // 用于存储所有的消息处理器
        private List<IMessageHandler>? handlers;

        private void RegisterEvent(IEventAggregator eventAggregator)
        {
            handlers = _containerProvider.Resolve<IEnumerable<IMessageHandler>>().ToList();
            foreach (var handler in handlers)
                handler.RegisterEvent(eventAggregator);
        }

    }
}
