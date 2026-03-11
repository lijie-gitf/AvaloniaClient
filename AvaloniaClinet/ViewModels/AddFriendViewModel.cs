using Avalonia.Controls;
using AvaloniaClinet.Common;
using AvaloniaClinet.Model;
using IM.Application.Dto;
using IM.Application.IManager;
using IM.Application.IServices;
using IM.Application.Services;
using IM.Model.Entity;
using IM.Shared.Enums;
using Prism.Navigation.Regions;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public class AddFriendViewModel : ViewModelBase, INavigationAware
    {
        private Window parntWindow;

        public long UserId { get; set; }
        /// <summary>
        /// 昵称 (可修改)
        /// </summary>
        private string? _nickName;
        public string? NickName
        {
            get => _nickName;
            set => this.RaiseAndSetIfChanged(ref _nickName, value);
        }

        /// <summary>
        /// 真实姓名 (可选，用于实名)
        /// </summary>

        private string? _realName;
        public string? RealName
        {
            get => _realName;
            set => this.RaiseAndSetIfChanged(ref _realName, value);
        }

        private Gender _gender;
        public Gender Gender
        {
            get => _gender;
            set => this.RaiseAndSetIfChanged(ref _gender, value);
        }

        //public string GenderName
        //{
        //    get
        //    {
        //        if (Gender == Gender.Male)
        //        {
        //            return "男";
        //        }
        //        return "女";

        //    }
        //}


        private readonly ObservableAsPropertyHelper<string> _genderName;
        public string GenderName => _genderName.Value;
        /// <summary>
        /// 邮箱
        /// </summary>
        private string _email;
        public string Email
        {
            get => _email;
            set => this.RaiseAndSetIfChanged(ref _email, value);
        }

        /// <summary>
        /// 电话
        /// </summary>
        private string _phoneNumber;
        public string PhoneNumber
        {
            get => _phoneNumber;
            set => this.RaiseAndSetIfChanged(ref _phoneNumber, value);
        }

        private string? _avatarUrl;
        public string? AvatarUrl
        {
            get => _avatarUrl;
            set => this.RaiseAndSetIfChanged(ref _avatarUrl, value);
        }

        private string _userAccount;
        public string UserAccount
        {
            get => _userAccount;
            set => this.RaiseAndSetIfChanged(ref _userAccount, value);
        }

        private string _note;
        public string Note
        {
            get => _note;
            set => this.RaiseAndSetIfChanged(ref _note, value);
        }

        /// <summary>
        /// 取消当前页，返回上一页
        /// </summary>
        public ReactiveCommand<Unit, Unit> GoBackCommand { get; }

        /// <summary>
        /// 申请好友
        /// </summary>
        public ReactiveCommand<Unit, Unit> ApplyFriendCommand { get; }

        private IUserManager _userManager;

        readonly IFriendService  _friendService;
        readonly ILocalService _localService;
        public AddFriendViewModel(IFriendService friendService, IUserManager userManager, ILocalService localService)
        {
            this.WhenAnyValue(x => x.Gender).Select(gen =>gen==Gender.Male?"男":"女").ToProperty(this, x =>x.GenderName, out _genderName);
            _friendService = friendService;
            _userManager=userManager;
            _localService= localService;
            GoBackCommand = ReactiveCommand.Create(GoBack);
            ApplyFriendCommand = ReactiveCommand.CreateFromTask(ApplyFriendAsync);
        }

        private void GoBack()
        {
            var reiong = RegionManager.GetRegionManager(parntWindow);
            var journal = reiong.Regions[RegionNames.PopupRegion]?.NavigationService?.Journal;
            if (journal.CanGoBack)
            {
                journal.GoBack();

            }//返回上一页，必须要上一个页面也是通过RequestNavigate导航进来的才行


        }

        private async Task ApplyFriendAsync()
        {
           var ack= await _friendService.ApplyFriendAsync(new IM.Application.Inputs.ApplyFriendInput {
            FromUserId= _userManager.UserInfo.UserId,
            ToUserId=this.UserId,
            Note=this.Note??string.Empty,
            Status=IMChat.FriendRequestStatus.Pending,
            Source=IMChat.FriendRequestSource.Search

           });
            if (ack.Status == 1)
            { 
              
            }
           GoBack();
        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            parntWindow = navigationContext.Parameters.GetValue<Window>("pwin");
            var userInfo = navigationContext.Parameters.GetValue<UserInfoDto>("userInfo");
            if (userInfo != null)
            {
                UserId = userInfo.UserId;
                NickName = userInfo.NickName;
                RealName = userInfo.RealName;
                Gender = userInfo.Gender;
                Email = userInfo.Email;
                PhoneNumber = userInfo.PhoneNumber;
                AvatarUrl = userInfo.AvatarUrl;
                UserAccount = userInfo.UserAccount;
            }

        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return false;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }
    }
}
