using Avalonia.Controls;
using AvaloniaClinet.Common;
using IM.Application.Dto;
using IM.Application.IServices;
using IM.Application.Services;
using Prism.Navigation;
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
    
    public class SearchFriendsViewModel : ViewModelBase, INavigationAware
    {
        private Window parntWindow;

        /// <summary>
        /// 搜索的关键字
        /// </summary>
        //private string _keyword;

        //public string Keyword
        //{
        //    get => _keyword;
        //    set => this.RaiseAndSetIfChanged(ref _keyword, value);
        //}

        /// <summary>
        /// 搜索用户
        /// </summary>
        public ReactiveCommand<string, Unit> SeachUserCommand { get; }

        public ReactiveCommand<UserInfoDto, Unit> NavigateToAddFriendCommand { get; }
        /// <summary>
        /// 搜索到的用户集合
        /// </summary>
        private ObservableCollection<UserInfoDto> _seaceUserSoures = new ObservableCollection<UserInfoDto>();


        public ObservableCollection<UserInfoDto> SeaceUserSoures
        {
            get => _seaceUserSoures;
            set => this.RaiseAndSetIfChanged(ref _seaceUserSoures, value);
        }

        private IUserAccountService _userAccountService;
        public SearchFriendsViewModel(IUserAccountService userAccountService)
        {
            _userAccountService= userAccountService;
            SeachUserCommand = ReactiveCommand.CreateFromTask<string>(SeachUserAsync);
            NavigateToAddFriendCommand = ReactiveCommand.Create<UserInfoDto>(NavigateToAddFriend);


        }


        #region 事件
        private async Task SeachUserAsync(string Keyword)
        {
            SeaceUserSoures.Clear();
           var data=await _userAccountService.SeachUserInfoAsync(Keyword);
            if (data != null && data.Count>0)
            {
                SeaceUserSoures.AddRange(data);
            }
           

        }
        private void NavigateToAddFriend(UserInfoDto userInfoDto)
        {
            var reiong = RegionManager.GetRegionManager(parntWindow);
            reiong.RequestNavigate(RegionNames.PopupRegion, nameof(AddFriendView), (x) =>
            {

            }, new NavigationParameters { { "pwin", parntWindow },{"userInfo",userInfoDto} });
        }
        #endregion

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            parntWindow = navigationContext.Parameters.GetValue<Window>("pwin");

        }
    }
}
