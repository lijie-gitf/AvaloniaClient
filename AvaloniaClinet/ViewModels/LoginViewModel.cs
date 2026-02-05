using Avalonia;
using AvaloniaClinet.Common;
using AvaloniaClinet.Manager;
using AvaloniaClinet.Maps;
using AvaloniaClinet.Model;
using AvaloniaClinet.Service;
using AvaloniaClinet.Views;
using IM.Application.IManager;
using IM.Application.IServices;
using IM.Application.Services;
using IM.Core.Client;
using IM.Model.Entity;
using Microsoft.Extensions.DependencyInjection;
using NetTaste;
using Prism.Ioc;
using Prism.Navigation.Regions;
using ReactiveUI;
using SqlSugar;
using System;
using System.Reactive;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {


        /// <summary>
        /// 用户账号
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
        /// 记住我
        /// </summary>
        private bool _rememberMe;

        public bool RememberMe
        {
            get => _rememberMe;
            set => this.RaiseAndSetIfChanged(ref _rememberMe, value);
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
        /// 登录中
        /// </summary>

        private bool _loading;
        public bool Loading
        {
            get => _loading;
            set => this.RaiseAndSetIfChanged(ref _loading, value);
        }

        /// <summary>
        /// 密码是否加密
        /// </summary>
        private bool _isPasswordVisible;
        public bool IsPasswordVisible
        {
            get => _isPasswordVisible;
            set => this.RaiseAndSetIfChanged(ref _isPasswordVisible, value);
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

        // 计算属性：根据可见性返回不同的 PasswordChar
        public char PasswordChar => IsPasswordVisible ? '\0' : '•';

        // 使用 ObservableAsPropertyHelper 包装计算属性
        private readonly ObservableAsPropertyHelper<bool> _canLogin;
        /// <summary>
        /// 控制登录按钮显示隐藏
        /// </summary>
        public ReactiveCommand<Unit, Unit> NavigateToUserRegisterCommand { get; }
        public bool CanLogin => _canLogin.Value;


        //导航
        readonly INavigationService _navigationService;


        readonly IUserAccountService _userAccountService;


        readonly IRegionManager _regionManager;

         readonly IUserManager _userManager;
        public LoginViewModel(INavigationService navigationService,  IUserAccountService userAccountService, IRegionManager regionManager,IUserManager userManager)
        {
            _navigationService = navigationService;
            _userAccountService= userAccountService;
            _regionManager= regionManager;
            _userManager= userManager;
            NavigateToUserRegisterCommand =ReactiveCommand.Create(UserRegisterNavigation);
              // 创建 Observable 来监听相关属性的变化
              var canLoginObservable = this.WhenAnyValue(
                x => x.UserAccount,
                x => x.Password,
                x => x.Loading,
                (user, pwd, load) =>
                    !string.IsNullOrWhiteSpace(user) &&
                    !string.IsNullOrWhiteSpace(pwd) &&
                    !load
                   );
            // 将 Observable 转换为属性
            _canLogin = canLoginObservable
                .ToProperty(this, x => x.CanLogin);
            //登录
            LoginCommand = ReactiveCommand.CreateFromTask(LoginAsync, this.WhenAnyValue(
            x => x.UserAccount,
            x => x.Password,
            (acount, passwor) => !string.IsNullOrWhiteSpace(acount) && !string.IsNullOrEmpty(passwor)));
            LoginCommand.CanExecute.Subscribe(canExec =>
            {
                Console.WriteLine($"命令 CanExecute: {canExec}");
            });

            TogglePasswordCommand = ReactiveCommand.Create(() =>
            {
                IsPasswordVisible = !IsPasswordVisible;

                // 触发 PasswordChar 更新
                this.RaisePropertyChanged(nameof(PasswordChar));
            });


        }
        #region 事件

        /// <summary>
        /// 跳转到注册
        /// </summary>
        private void UserRegisterNavigation()
        {
            _regionManager.RequestNavigate(RegionNames.LoginRegion, nameof(UserRegisterView));
        }
        /// <summary>
        /// 登录事件
        /// </summary>
        public ReactiveCommand<Unit, Unit> LoginCommand { get; }

        // 密码明文加密切换
        public ReactiveCommand<Unit, Unit> TogglePasswordCommand { get; }


        //public CornerRadius _borderCornerRadius = new CornerRadius(10, 10, 10, 10);
        //public CornerRadius BorderCornerRadius
        //{
        //    get => _borderCornerRadius;
        //    set => this.RaiseAndSetIfChanged(ref _borderCornerRadius, value);
        //}
        private async Task LoginAsync()
        {
            Loading = true;

            var userInfoDto =await _userAccountService.GetLoginAccountAsync(new IM.Application.Inputs.LoginInput {UserAccount=this.UserAccount, Password=this.Password });
            if (userInfoDto == null)
            {
                this.PromptMsg = "账号或密码错误！";
                Loading = false;
                IsLoadError = true;


            }
            else
            {
                var userInfo = userInfoDto.Map(new UserInfo());
                UserInfo.SetUserInfo(userInfo);
                using (var scop = App.Current.Container.CreateScope())
                {
                    var db = scop.Resolve<ISqlSugarClient>();
               

                    db.AsTenant().GetConnection("Message").DbMaintenance.CreateDatabase();//建库
                    db.AsTenant().GetConnection("Session").DbMaintenance.CreateDatabase();//建库
                    db.AsTenant().GetConnection("Session").CodeFirst.InitTables<Conversations>();//建表
                    db.AsTenant().GetConnection("Session").CodeFirst.InitTables<ConversationMembers>();//建表
                    db.AsTenant().GetConnection("Session").CodeFirst.InitTables<Test>();//建表
                    db.AsTenant().GetConnection("Message").CodeFirst.InitTables<Messages>();//建表
                }
                _userManager.UserInfo=userInfoDto;
                TranslateWindowHelper.TranslateToMainWindow();
              
                //_mainWindow.CurrentPage = _navigationService.NavigateTo<MainViewModel>();
                IsLoadError = false;
                Loading = false;
                _regionManager.RegisterViewWithRegion(RegionNames.MainRegion, nameof(MainView));
            }
            Console.WriteLine(UserAccount);
   
        
        }
        #endregion
    }
}
