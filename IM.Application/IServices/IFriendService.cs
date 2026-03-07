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
    /// 好友
    /// </summary>
    public interface IFriendService
    {

        /// <summary>
        /// 好友申请
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ApplyFriendDto> ApplyFriendAsync(ApplyFriendInput input);
        /// <summary>
        /// 回复好友请求
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<bool> ReplyFriendAsync(ReplyFriendInput input);
    }
}
