using Avalonia.Controls;
using IM.Application.Dto;
using IM.Application.IServices;
using IM.Application.Services;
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
    
    public class SearchFriendsViewModel : ViewModelBase
    {

    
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
            //SeaceUserSoures.Add(new UserInfoDto
            //{
            //    UserName = "黑山老妖",
            //    Avatar= "avares://AvaloniaClinet/Assets/images/tx1.png"
            //});
            //SeaceUserSoures.Add(new UserInfoDto
            //{
            //    UserName = "燕赤霞",
            //    Avatar = "avares://AvaloniaClinet/Assets/images/tx2.png"
            //});
            //SeaceUserSoures.Add(new UserInfoDto
            //{
            //    UserName = "宁采臣",
            //    Avatar = "avares://AvaloniaClinet/Assets/images/tx3.png"
            //});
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
        #endregion
    }
}
