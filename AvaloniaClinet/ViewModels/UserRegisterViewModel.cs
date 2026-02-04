using Avalonia.Media;
using Avalonia.Media.Fonts;
using AvaloniaClinet.Common;
using AvaloniaClinet.Model;
using IM.Application.Inputs;
using IM.Application.IServices;
using IM.Shared.Enums;
using Prism.Navigation.Regions;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public class UserRegisterViewModel: ViewModelBase, INavigationAware
    {

        /// <summary>
        /// 登录中
        /// </summary>

        private bool _loading;
        public bool Loading
        {
            get => _loading;
            set => this.RaiseAndSetIfChanged(ref _loading, value);
        }

        /// <summary>
        /// 全局唯一用户名 (用于登录和展示，唯一索引)
        /// </summary>

        private string _userAccount;
        public string UserAccount
        {
            get => _userAccount;
            set => this.RaiseAndSetIfChanged(ref _userAccount, value);

        }


        /// <summary>
        /// 密码
        /// </summary>

        private string _password;
        public string Password
        {
            get => _password;
            set => this.RaiseAndSetIfChanged(ref _password, value);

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


        private int _genderSelectIndex=0;

        public int GenderSelectIndex
        {
            get => _genderSelectIndex;
            set => this.RaiseAndSetIfChanged(ref _genderSelectIndex, value);
        }
        /// <summary>
        /// 性别
        /// </summary>
        private  SelectItem<Gender> _selectGender ;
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

        /// <summary>
        /// 提示
        /// </summary>
        private string _promptMsg;

        public string PromptMsg
        {
            get => _promptMsg;
            set => this.RaiseAndSetIfChanged(ref _promptMsg, value);

        }
        /// <summary>
        /// 是否显示异常信息
        /// </summary>
        private bool _isLoadError;
        public bool IsLoadError
        {
            get => _isLoadError;
            set => this.RaiseAndSetIfChanged(ref _isLoadError, value);
        }

        public List<SelectItem<Gender>> Genders => new List<SelectItem<Gender>> {  new SelectItem<Gender> { Name = "男", Value = Gender.Male }, new SelectItem<Gender> { Name = "女", Value = Gender.Female } };
       
        /// <summary>
        /// 注册用户
        /// </summary>
        public ReactiveCommand<Unit, Unit> UserRegisterCommand { get; }

        /// <summary>
        /// 返回上一个视图
        /// </summary>
        public ReactiveCommand<Unit, Unit> CanGoBackCommand { get; }
        private readonly IUserAccountService _userAccountService;
        private readonly IRegionManager _regionManager;
        public UserRegisterViewModel(IRegionManager regionManager, IUserAccountService userAccountService)
        {
            _regionManager = regionManager;
            _userAccountService= userAccountService;
            UserRegisterCommand=ReactiveCommand.CreateFromTask(UserRegister);
         
            CanGoBackCommand =ReactiveCommand.Create(GoBack);
            
        }

        #region 事件

        private void GoBack()
        {
            //var region = _regionManager.Regions[RegionNames.LoginRegion];
            //var journal = _regionManager.Regions[RegionNames.LoginRegion]?.NavigationService?.Journal;
            //if (journal.CanGoBack)
            //{
            //    journal.GoBack();

            //}//返回上一页，必须要上一个页面也是通过RequestNavigate导航进来的才行

            _regionManager.RequestNavigate(RegionNames.LoginRegion, nameof(LoginlView));
        }
        private async Task UserRegister()
        {
            IsLoadError = false;
            Loading = true;
            var input = new UserRegisterInput();
            if (string.IsNullOrEmpty(UserAccount) || string.IsNullOrEmpty(Password)
                || string.IsNullOrEmpty(NickName) || string.IsNullOrEmpty(RealName)
                || string.IsNullOrEmpty(PhoneNumber) || string.IsNullOrEmpty(Email))
            {
                PromptMsg = "存在未填信息";
                IsLoadError = true;
                Loading = false;
                return;
            }
           
            input.UserAccount = UserAccount;
            input.Password = Password;
            input.NickName=NickName;
            input.RealName=RealName;
            input.Gender = SelectGender.Value;
            input.PhoneNumber = PhoneNumber;
            input.Email= Email;
            var result=await _userAccountService.UserRegisterAsync(input);
            if (!result.IsSuccess)
            {
                PromptMsg = result.Message;
;
                IsLoadError = true;
            }
            Loading = false;
        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            //导航到该视图时触发
            //var id = navigationContext.Parameters.GetValue<int>("id");
            //var title = navigationContext.Parameters["title"]?.ToString();
            Console.WriteLine("aa");
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            //决定是否复用当前 ViewModel 实例,返回true时复用，否则创建新实例
            return true;

        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
            //当视图被导航离开（即将被替换或移除）时调用。
        }
        #endregion




    }


}
