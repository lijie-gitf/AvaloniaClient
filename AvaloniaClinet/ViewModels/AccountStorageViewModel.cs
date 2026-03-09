using AvaloniaClinet.Manager;
using AvaloniaClinet.Model;
using IM.Application.IManager;
using IM.Application.IServices;
using IM.Application.Services;
using IM.Shared.Enums;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public class AccountStorageViewModel : ViewModelBase
    {
        /// <summary>
        /// 全局唯一用户名 (用于登录和展示，唯一索引)
        /// </summary>

        private string _userAccount;
        public string UserAccount
        {
            get => _userAccount;
            set => this.RaiseAndSetIfChanged(ref _userAccount, value);

        }

        private string _vatarLocalPath;

        public string AvatarLocalPath
        {
            get => _vatarLocalPath;
            set => this.RaiseAndSetIfChanged(ref _vatarLocalPath, value);
        }

        /// <summary>
        /// 昵称 (可修改)
        /// </summary>
        private string _nickName;

        public string NickName
        {
            get => _nickName;
            set => this.RaiseAndSetIfChanged(ref _nickName, value);

        }

        /// <summary>
        /// 真实姓名 (可选，用于实名)
        /// </summary>

        private string _realName;
        public string RealName
        {
            get => _realName;
            set => this.RaiseAndSetIfChanged(ref _realName, value);
        }


        private int _genderSelectIndex = 0;

        public int GenderSelectIndex
        {
            get => _genderSelectIndex;
            set => this.RaiseAndSetIfChanged(ref _genderSelectIndex, value);
        }
        /// <summary>
        /// 性别
        /// </summary>
        private SelectItem<Gender> _selectGender;
        public SelectItem<Gender> SelectGender
        {
            get => _selectGender;
            set => this.RaiseAndSetIfChanged(ref _selectGender, value);
        }


        /// <summary>
        /// 手机号 (唯一索引，用于登录和找回)
        /// </summary>

        private string? _phoneNumber;
        public string? PhoneNumber
        {
            get => _phoneNumber;
            set => this.RaiseAndSetIfChanged(ref _phoneNumber, value);
        }

        /// <summary>
        /// 邮箱 (唯一索引，用于登录和通知)
        /// </summary>

        private string? _email;
        public string? Email
        {
            get => _email;
            set => this.RaiseAndSetIfChanged(ref _email, value);
        }

        public List<SelectItem<Gender>> Genders => new List<SelectItem<Gender>> { new SelectItem<Gender> { Name = "男", Value = Gender.Male }, new SelectItem<Gender> { Name = "女", Value = Gender.Female } };
        public ReactiveCommand<uint, uint> UpdateUserInfo;
        private readonly IUserManager _userManager;
        private readonly ILocalService _localUserService;
        private readonly IUserAccountService _userAccountService;
        public AccountStorageViewModel(IUserManager userManager, ILocalService localUserService, IUserAccountService userAccountService) :base()
        {
            _userManager= userManager;
            _localUserService = localUserService;
            AvatarLocalPath = _userManager.UserInfo?.AvatarLocalPath;
            _userAccountService= userAccountService;
            InitData();
        }
        public AccountStorageViewModel()
        {
            
        }
        private void InitData()
        {
            var userInfo = _localUserService.GetUserById(_userManager.UserInfo.UserId);
            if (userInfo != null)
            {
                UserAccount = userInfo.UserAccount;
                NickName = userInfo.NickName;
                RealName = userInfo.RealName;
                SelectGender = Genders.FirstOrDefault(x=>x.Value==userInfo.Gender);
                GenderSelectIndex = Genders.FindIndex(x=>x.Value==SelectGender.Value);
                PhoneNumber = userInfo.PhoneNumber;
                Email=userInfo.Email;

            }
        }
        public async Task<bool> UpdateUserInfoAsync()
        {
            var bl= await _userAccountService.UpdateUserInfoAsync(_userManager.UserInfo.UserId, new IM.Application.Inputs.UserInfoIntput
            {
                NickName = this.NickName,
                RealName = this.RealName,
                Gender=SelectGender.Value,
                PhoneNumber=this.PhoneNumber,
                Email=this.Email
            });
            if (bl)
            { 
                _userManager.UserInfo.NickName= this.NickName;
                _userManager.UserInfo.RealName= this.RealName;
                _userManager.UserInfo.Gender=SelectGender.Value;
                _userManager.UserInfo.PhoneNumber = this.PhoneNumber;
                _userManager.UserInfo.Email = this.Email;
                await _localUserService.UpdateUserInfoAsync(_userManager.UserInfo.UserId, new IM.Application.Inputs.UserInfoIntput
                {
                    NickName = this.NickName,
                    RealName = this.RealName,
                    Gender = SelectGender.Value,
                    PhoneNumber = this.PhoneNumber,
                    Email = this.Email
                });
            }
            return bl;
        }


    }
}
