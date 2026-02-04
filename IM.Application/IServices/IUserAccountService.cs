using IM.Application.Dto;
using IM.Application.Inputs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.IServices
{
    /// <summary>
    /// 用户账号接口
    /// </summary>
    public interface IUserAccountService
    {
        /// <summary>
        /// 账号登录，返回用户信息
        /// </summary>
        /// <returns></returns>
        Task<UserInfoDto> GetLoginAccountAsync(LoginInput input);

        /// <summary>
        /// 注册用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<UserRegisterDto> UserRegisterAsync(UserRegisterInput input);
    }
}
