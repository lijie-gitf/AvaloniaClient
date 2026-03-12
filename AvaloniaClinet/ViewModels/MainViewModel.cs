using AsyncImageLoader;
using Avalonia;
using AvaloniaClinet.Common;
using AvaloniaClinet.Model;
using AvaloniaClinet.Service;
using IM.Application.Events;
using IM.Application.IManager;
using IM.Application.Inputs;
using IM.Application.IServices;
using IM.Application.Publishers;
using IM.Application.Services;
using IM.Core.Client;
using IM.Core.Helper;
using IM.Model.Entity;
using IM.Shared.Enums;
using IM.Sqlsugar.Db;
using IMChat;
using Prism.Ioc;
using ReactiveUI;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Net.NetworkInformation;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace AvaloniaClinet.ViewModels;

public class MainViewModel : ViewModelBase
{
    #region  配置设置菜单弹出内容，这里是用mvvm绑定的示列
    /// <summary>
    /// 设置菜单
    /// </summary>
    public ObservableCollection<MenuData> SettingMenus { get; } = new()
    {
        new MenuData
        {
            Header = "设置",
            Command = new RelayCommand(() => Console.WriteLine("设置"))

        },
        new MenuData
        {
            Header = "意见反馈",

        }
    };
    #endregion



    public int _count;
    public int Count
    {
        get => _count;
        set => this.RaiseAndSetIfChanged(ref _count, value);
    }

 
    public string _sendMessage;
    public string SendMessage
    {
        get => _sendMessage;
        set => this.RaiseAndSetIfChanged(ref _sendMessage, value);
    }



    /// <summary>
    /// 导航属性
    /// </summary>

    private ObservableAsPropertyHelper<LeftNavigationPageState> _pageState;

    public LeftNavigationPageState PageState => _pageState.Value;


    public ReactiveCommand<Unit, Unit> NavigateToEmailCommand { get; }

    public ReactiveCommand<Unit, Unit> NavigateToFileCommand { get; }

    public ReactiveCommand<Unit, Unit> NavigateToChatCommand { get; }

    public ReactiveCommand<Unit, Unit> NavigateAddressBookCommand { get; }

    // 加载成功命令
    public ReactiveCommand <ImageLoadedCommandParameter,Unit> AvatarLoadedCommand { get; }

    public ReactiveCommand<ImageLoadedCommandParameter, Unit> AvatarFailedCommand { get; }


    private ViewModelBase _currentPgae;
    public ViewModelBase CurrentPage
    {
        get => _currentPgae;

        set => this.RaiseAndSetIfChanged(ref _currentPgae, value);

    }

    private IUserManager _userManager;
    public IUserManager UserManager
    {
        get => _userManager;

        set => this.RaiseAndSetIfChanged(ref _userManager, value);

    }

    private string _acitUrl;
    public string AcitUrl
    {
        get => _acitUrl;

        set => this.RaiseAndSetIfChanged(ref _acitUrl, value);
    }

    readonly INavigationService _navigationService;

    readonly IChatMessagePublisher _publisher;

    readonly ILocalService _localServicel;

    readonly IUserAccountService _userAccountService;


    public MainViewModel(INavigationService navigationService,IUserManager userManager, 
        IChatMessagePublisher publisher, ILocalService localServicel, IUserAccountService userAccountService)
    {
        _navigationService = navigationService;

        CurrentPage = _navigationService.NavigateTo<UserChatControlViewModel>();
        UserManager = userManager;
        _publisher= publisher;
        _localServicel= localServicel;
        _userAccountService= userAccountService;
        this.WhenAnyValue(x => x.CurrentPage)
            .Select(pageType => new LeftNavigationPageState
            {
                IsChatPage=CurrentPage is UserChatControlViewModel,
                IsAddressBook= CurrentPage is AddressBookViewModel,
                IsEmailPage =CurrentPage is Page1Model,
                IsFilePage=CurrentPage is Page1Mode2
            }).ToProperty(this,x=>x.PageState,out _pageState);
            

        NavigateToEmailCommand = ReactiveCommand.Create(() =>
        {
           
            CurrentPage = _navigationService.NavigateTo<Page1Model>();
        });
        NavigateToFileCommand = ReactiveCommand.Create(() =>
        {

            CurrentPage = _navigationService.NavigateTo<Page1Mode2>();
        });
        NavigateToChatCommand = ReactiveCommand.Create(() =>
        {
            Count += 1;
            CurrentPage = _navigationService.NavigateTo<UserChatControlViewModel>();
        });
        NavigateAddressBookCommand = ReactiveCommand.Create(() =>
        {
            CurrentPage = _navigationService.NavigateTo<AddressBookViewModel>();
        });
        //订阅好友同意
        _publisher.SubscribeReplyFriend(SubscribeReplyFriendAsync);
        AvatarLoadedCommand = ReactiveCommand.CreateFromTask<ImageLoadedCommandParameter>(async (p) =>
        {
            if (p.Success)
            {
                if (p.LoadStatus == ImageLoadStatus.Loaded)
                {
                    var rr = this.UserManager.UserInfo.AvatarLocalPath;
                    var userId = (long)p.CommandParameter;
                    //this.UserManager.UserInfo.AvatarLocalPath = p.LocalPath;

                    await _localServicel.UpdateAvatarAsync(userId,p.LocalPath,p.ImageUrl);
                }
            }
            Console.WriteLine(p);
           
        });
        AvatarFailedCommand = ReactiveCommand.CreateFromTask<ImageLoadedCommandParameter>((p) =>
        {
            Console.WriteLine(p);
            return Task.CompletedTask;
        });

    
    }

    private async Task SubscribeReplyFriendAsync(object obj,ReplyFriendEventArgs args)
    {
        
      
        
        if (await _localServicel.FriendRequestAnyAsync(args.Data.RequestId))
        {
           await _localServicel.ReplyFriendAsync(new IM.Application.Inputs.ReplyFriendAckInput {
            Status = args.Data.Status,
               ServerTime = args.Data.ServerTime,
               Notice = args.Data.Notice,
               RequestId= args.Data.RequestId,
               ReplyMessage = args.Data.ReplyMessage,

           });
           
            if (args.Data.Status == IMChat.FriendRequestStatus.Accepted)
            {
                //如果是同意，建立本地会话
                var friendRequest =await _localServicel.GetFriendRequestAsync(args.Data.RequestId);
                var conversationId = ChatHelper.GenerateConversationId(ConversationType.Single, friendRequest.FromUserId, friendRequest.ToUserId);
                if (!await _localServicel.ConversationIsAnyAsync(conversationId))
                {
                    var conversations = new Conversations
                    {
                        ConversationId = ChatHelper.GenerateConversationId(ConversationType.Single, friendRequest.FromUserId, friendRequest.ToUserId),
                        Type = ConversationType.Single,
                        CreatorId = friendRequest.FromUserId,
                    };
                    //建立会话成员
                    var fromUserMember = new AddConversationMemberInput
                    {
        
                        ConversationId = conversations.ConversationId,
                        UserId = friendRequest.FromUserId,
                        Alias = friendRequest.FromUserSnapshot.NickName,
                        //CustomAvatar = Path.Combine(StorageManagement.StoragePathBase, "Avatar", $"{Guid.NewGuid().ToString()}.png"),
                        ServerCustomAvatar = friendRequest.FromUserSnapshot.AvatarUrl

                    };
                    var toUserMember = new AddConversationMemberInput
                    {
                      
                        ConversationId = conversations.ConversationId,
                        UserId = friendRequest.ToUserId,
                        Alias = friendRequest.ToUserSnapshot.NickName,
                        //CustomAvatar =Path.Combine(StorageManagement.StoragePathBase,"Avatar",$"{Guid.NewGuid().ToString()}.png"),
                        ServerCustomAvatar=  friendRequest.ToUserSnapshot.AvatarUrl

                    };
                    try
                    {
                        await _localServicel.AddConversationAsync(new AddConversationInput
                        {
                            ConversationId = conversationId,
                            Type = ConversationType.Single,
                            CreateUserId = _userManager.UserInfo.UserId
                        });
                        await _localServicel.AddConversationMemberAsync(new List<AddConversationMemberInput> { fromUserMember, toUserMember });
                    }
                    catch (Exception ex)
                    { 
                    
                    }

                 
                    //往ui会话列表写入数据
                    var userChatViewModel= App.Current.Container.Resolve<UserChatControlViewModel>();
                    var curreUserMember = fromUserMember;
                    var rectUserMember = toUserMember;
                    if (fromUserMember.UserId != _userManager.UserInfo.UserId)
                    {
                        rectUserMember = fromUserMember;
                        curreUserMember = toUserMember;
                    }
                    //拉取好友信息
                    var toUser =await _userAccountService.GetUserByIdAsync(rectUserMember.UserId);
                    await _localServicel.AddContactAsync(new AddUserInfoInput
                    {
                        UserAccount=toUser.UserAccount,
                        UserId= toUser.UserId,
                        NickName=toUser.NickName,
                        RealName=toUser.RealName,
                        Gender=toUser.Gender,
                        AvatarUrl=toUser.AvatarUrl,
                        PhoneNumber=toUser.PhoneNumber,
                        Email=toUser.Email
                    });
                    var addViewModel = new ConversationListViewModel
                    {
                        UserId = rectUserMember.UserId,
                        UnreadCount = 0,
                        Name = rectUserMember.Alias,
                        AvatarUrl = rectUserMember.ServerCustomAvatar,
                        AvatarLocalPath = rectUserMember.CustomAvatar,
                        LastTime = DateTime.Now,
                        LastMessage = "",
                        ConversationId = conversations.ConversationId,
                        ChatSession = new ChatSession { ConversationId = conversations.ConversationId, ReceiverId = rectUserMember.UserId }
                    };
                    userChatViewModel.ConversationsMessages.Add(addViewModel);
                    var selectIndex = userChatViewModel.ConversationsMessages.IndexOf(addViewModel);
                    CurrentPage = _navigationService.NavigateTo<UserChatControlViewModel>();
                    userChatViewModel.SelectIndex = selectIndex;
                }

            }
        }
    }


}
