using IM.Application.Dto;
using IM.Application.Inputs;
using IM.Application.IServices;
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
        public Task<UserInfoDto> GetLoginAccountAsync(LoginInput input)
        {
            if (input.Password == "123456")
            {
                return Task.FromResult(new UserInfoDto {UserId=1,UserName="张三"});
            }
            return Task.FromResult(default(UserInfoDto));
        }
    }
}
