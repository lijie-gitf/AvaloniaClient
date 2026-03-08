using Avalonia;
using AvaloniaClinet.Common;
using AvaloniaClinet.Manager;
using AvaloniaClinet.Maps;
using AvaloniaClinet.Model;
using AvaloniaClinet.Service;
using AvaloniaClinet.Views;
using IM.Application.Dto;
using IM.Application.IManager;
using IM.Application.IServices;
using IM.Application.Result;
using IM.Application.Services;
using IM.Core.Client;
using IM.Model.Entity;
using IM.Shared.Enums;
using Microsoft.Extensions.DependencyInjection;
using NetTaste;
using Prism.Ioc;
using Prism.Navigation.Regions;
using ReactiveUI;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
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
        private readonly HttpClient _httpClient;

        public LoginViewModel(INavigationService navigationService,  IUserAccountService userAccountService, 
            IRegionManager regionManager,IUserManager userManager, IHttpClientFactory httpClientFactory)
        {
            _navigationService = navigationService;
            _userAccountService= userAccountService;
            _regionManager= regionManager;
            _userManager= userManager;
            _httpClient = httpClientFactory.CreateClient("IM_ServerClient");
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
                    db.AsTenant().GetConnection("Session").DbMaintenance.CreateDatabase();//建库
                    db.AsTenant().GetConnection("Message").CodeFirst.InitTables<Conversations>();//建表
                    db.AsTenant().GetConnection("Message").CodeFirst.InitTables<ConversationMember>();//建表
                    db.AsTenant().GetConnection("Session").CodeFirst.InitTables<UserSyncRecord>();//建表
                    db.AsTenant().GetConnection("Session").CodeFirst.InitTables<Users>();//建表
                    db.AsTenant().GetConnection("Message").DbMaintenance.CreateDatabase();//建库
                    db.AsTenant().GetConnection("Message").CodeFirst.InitTables<Messages>();//建表
                    db.AsTenant().GetConnection("Session").CodeFirst.InitTables<Test>();//建表
                    db.AsTenant().GetConnection("Session").CodeFirst.InitTables<FriendRequest>();//建表
                    db.AsTenant().GetConnection("Message").CodeFirst.InitTables<MsgSyncRecord>();//

                    var userDb = db.AsTenant().GetConnection("Session");
                    await SyncUserDataAsync(userDb, userInfo.UserId);
                    var user=await userDb.Queryable<Users>().FirstAsync(x => x.UserId == userInfo.UserId);
                    userInfo.NickName = user.Nickname;
                    user.RealName = user.RealName;
                    userInfo.Email = user.Email;
                    user.AvatarUrl= user.AvatarLocalPath;
                    user.Gender= user.Gender;
                    user.PhoneNumber=user.PhoneNumber;
                    UserInfo.SetUserInfo(userInfo);
                    userInfoDto.NickName = user.Nickname;
                    userInfoDto.RealName = user.RealName;
                    userInfoDto.AvatarLocalPath = user.AvatarLocalPath;
                    userInfoDto.Email = user.Email;
                    userInfoDto.AvatarUrl = "Avatar\\ce1661c7-586e-4be5-905d-7ed01802d571.png";


                }
                _userManager.UserInfo=userInfoDto;
                TranslateWindowHelper.TranslateToMainWindow();
              
                //_mainWindow.CurrentPage = _navigationService.NavigateTo<MainViewModel>();
                IsLoadError = false;
                Loading = false;
           
            }
            Console.WriteLine(UserAccount);
   
        
        }
        /// <summary>
        /// 同步用户数据
        /// </summary>
        /// <param name="userId"></param>
        /// <param name=""></param>
        /// <returns></returns>
        private async Task SyncUserDataAsync(ISqlSugarClient sqlSugarClient, long userId)
        {
            long lastTime = 0;
           
            var lastRecord = await sqlSugarClient.Queryable<UserSyncRecord>().Where(x => x.Code == "user").OrderByDescending(x => x.LastSysnTime).FirstAsync();
            if (lastRecord != null)
            {
                lastTime = lastRecord.LastSysnTime;
            }
            var resp = await _httpClient.GetAsync($"SyncData/Friend/{userId}/user/{lastTime}");
            if (resp.StatusCode != HttpStatusCode.OK)
            {
                throw new Exception("同步用户数据出错");
            }
            var result = await resp.Content.ReadFromJsonAsync<ApiResult<List<SyncUserInfoDto>>>();
            if (result.Code == 1 && result.Data != null)
            {
        
                var oldUsers =  await sqlSugarClient.Queryable<Users>().ToListAsync();
                List<Users> addUsers = result.Data.Where(f => !oldUsers.Any(x => x.UserId == f.UserId))
                    .Select(x => new Users
                    {
                        UserId = x.UserId,
                        UserAccount = x.UserAccount,
                        Nickname = x.NickName,
                        RealName = x.RealName,
                        AvatarUrl = x.AvatarUrl??"",
                        //AvatarLocalPath = Path.Combine(StorageManagement.StoragePathBase, "Avatar", $"{Guid.NewGuid().ToString()}.png"),
                        Gender = x.Gender,
                        PhoneNumber = x.PhoneNumber,
                        Email = x.Email,
                        IsContact = true
                    }).ToList();
                var deletUserIds = result.Data.Where(x => x.Status == 3).Select(x => x.UserId).ToList();
                List<Users> deleteUsers = oldUsers.Where(f => deletUserIds.Contains(f.UserId)).ToList();
                var ids = addUsers.Select(x => x.UserId).ToList();
                var updateUsers = result.Data.Where(x => !ids.Contains(x.UserId)).ToList();
                List<Users> updataUsers = new List<Users>();
              
                foreach (var user in updateUsers)
                {
                    var updateUser = oldUsers.FirstOrDefault(x => x.UserId == user.UserId);
                    if (updateUser != null)
                    {
                        updateUser.UserAccount = user.UserAccount;
                        updateUser.Nickname = user.NickName;
                        updateUser.RealName = user.RealName;
                        if (updateUser.AvatarUrl != user.AvatarUrl)
                        {
                            updateUser.AvatarLocalPath = string.Empty;
                        }
                        updateUser.AvatarUrl = user.AvatarUrl??"";
                        updateUser.Gender = user.Gender;
                        updateUser.PhoneNumber = user.PhoneNumber;
                        updateUser.Email = user.Email;
                        updataUsers.Add(updateUser);
                    }
                }
                sqlSugarClient.DeleteableByObject(deleteUsers).ExecuteCommand();
                sqlSugarClient.InsertableByObject(addUsers).ExecuteCommand();

                sqlSugarClient.Updateable(updataUsers).ExecuteCommand();
                sqlSugarClient.InsertableByObject(new UserSyncRecord
                {
                    Code = "user",
                    LastSysnTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                    CreateTime = DateTime.Now
                }).ExecuteCommand();
            }
        }
        #endregion
    }
}
