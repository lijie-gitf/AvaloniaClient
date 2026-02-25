using Avalonia.Collections;
using AvaloniaClinet.ViewModels;
using IM.Application;
using IM.Application.Dto;
using IM.Application.Events;
using IM.Application.IManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Manager
{

    
    public class UserManager:IUserManager
    {
        public bool IsLogin { get; private set; } = false;

        public ContactState CurrentContactState { get; set; }

        private UserInfoDto _userInfo;

        public UserInfoDto UserInfo
        {
            get
            {
                return _userInfo;
            }
            set { _userInfo = value; }
        }

      

    }
}
