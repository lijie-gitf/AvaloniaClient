using IM.Application.IServices;
using IM.Shared.Enums;
using Prism.Navigation.Regions;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace AvaloniaClinet.ViewModels
{
    public class ReplyFriendViewModel: ViewModelBase, INavigationAware
    {
        public long UserId { get; set; }

        public string RequestId { get; set; }
        /// <summary>
        /// 昵称 (可修改)
        /// </summary>
        private string? _nickName;
        public string? NickName
        {
            get => _nickName;
            set => this.RaiseAndSetIfChanged(ref _nickName, value);
        }

     
    

        private string _note;
        public string Note
        {
            get => _note;
            set => this.RaiseAndSetIfChanged(ref _note, value);
        }
        /// <summary>
        /// 头像
        /// </summary>
        private string? _avatarUrl;
        public string? AvatarUrl
        {
            get => _avatarUrl;
            set => this.RaiseAndSetIfChanged(ref _avatarUrl, value);
        }

        private string _genderName;
        public string GenderName
        {
            get => _genderName;
            set => this.RaiseAndSetIfChanged(ref _genderName, value);
        }

        public ReactiveCommand<IMChat.FriendRequestStatus, Unit> ReplyFriendCommand { get; }
        public event EventHandler CloseRequested;
      
        readonly IFriendService _friendService;
        readonly ILocalService _localService;
        public ReplyFriendViewModel(ILocalService localService, IFriendService friendService)
        {
            _localService=localService;
            _friendService=friendService;
          
            ReplyFriendCommand = ReactiveCommand.CreateFromTask<IMChat.FriendRequestStatus>(ReplyFriendAsync);

        }


        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            var resuestId = navigationContext.Parameters.GetValue<string>("requestId");
            Task.Run(async () =>
            {
                var dto =await _localService.GetFriendRequestSnapshotAsync(resuestId);
                if (dto != null) {
                    this.NickName = dto.NickName;
                    this.Note = dto.Note;
                    this.AvatarUrl = dto.AvatarUrl;
                    this.UserId= dto.UserId;
                    this.GenderName = dto.GenderName;
                    RequestId = resuestId;
                }
            });
         
        }

        private async Task ReplyFriendAsync(IMChat.FriendRequestStatus status)
        {
           var dto= await _friendService.ReplyFriendAsync(new IM.Application.Inputs.ReplyFriendInput { 
               RequestId=this.RequestId,
               Status=status
            });
            CloseRequested?.Invoke(this,EventArgs.Empty);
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
