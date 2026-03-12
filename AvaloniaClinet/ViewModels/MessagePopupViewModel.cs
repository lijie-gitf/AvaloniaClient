using AvaloniaClinet.Manager;
using DynamicData;
using IM.Application.Dto;
using IM.Application.IManager;
using IM.Application.IServices;
using IM.Application.Publishers;
using IM.Application.Services;
using IM.Model.Entity;
using IMChat;
using Prism.Ioc;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public class MessagePopupViewModel : ViewModelBase
    {

        /// <summary>
        /// 托盘列表
        /// </summary>

        private ObservableCollection<MessagePopupBase> _message = new ObservableCollection<MessagePopupBase>();


        public ObservableCollection<MessagePopupBase> Messages
        {
            get => _message;
            set => this.RaiseAndSetIfChanged(ref _message, value);
        }

        readonly IContainerProvider _containerProvider;
        readonly IFriendService _friendService;
        readonly IUserManager _userManager;
        public MessagePopupViewModel(IContainerProvider containerProvider, IFriendService friendService, IUserManager userManager)
        {
            _containerProvider = containerProvider;
            _friendService= friendService;
            _userManager= userManager;
            Task.Run(async () =>
            {
                using (var scop = _containerProvider.CreateScope())
                {
                    var _localService = scop.Resolve<ILocalService>();
                    var iPublisher= scop.Resolve<IChatMessagePublisher>(); 
                    var dtos = await _localService.GetMessagePopupFriendListAsync(_userManager.UserInfo.UserId);
                    if (dtos != null)
                    {
                        var models = dtos.Select(x => new TrayIconMessageDto
                        {

                            Title = x.Title,
                            Time = x.Time,
                            RequestId = x.RequestId,
                            FromUserId = x.FromUserId,
                            Message = x.Note,
                            MessageType = x.MessageType
                        }).ToList();
                        foreach (var item in models)
                        {
                            await iPublisher.PushTrayIconAsync(item);
                        }
                  
                    }
                }
            });
       
        }

        /// <summary>
        /// 已读好友申请
        /// </summary>
        /// <returns></returns>
        public async Task<bool> ReadFriendRequestAsync(string requestId)
        {

            using (var scop = _containerProvider.CreateScope())
            {
                var friendService = scop.Resolve<IFriendService>();
                var bl =await friendService.ApplyFriendReadAsync(requestId);
                if (bl)
                {
                    var _localService = scop.Resolve<ILocalService>();
                    await _localService.ReadFriendRequestAsync(requestId);
                }
             
           
            }
            return true;

        }
    }
}
