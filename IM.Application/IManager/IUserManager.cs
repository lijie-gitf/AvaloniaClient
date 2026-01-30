using Avalonia.Collections;
using IM.Application.Dto;
using IM.Application.Events;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.IManager
{
  

    public interface IUserManager
    {
        // 是否登录
        bool IsLogin { get; }

        ContactState CurrentContactState { get; set; }

        /// <summary>
        /// 登录用户信息
        /// </summary>
        UserInfoDto UserInfo { get; set; }






    }
}
