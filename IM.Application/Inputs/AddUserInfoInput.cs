using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Inputs
{
    /// <summary>
    /// 新增用户参数
    /// </summary>
    public class AddUserInfoInput:UserInfoIntput
    {
        public string UserAccount { get; set; }

        public long UserId { get; set; }
    }
}
