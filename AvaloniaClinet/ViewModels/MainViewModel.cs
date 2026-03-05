using Avalonia;
using AvaloniaClinet.Model;
using AvaloniaClinet.Service;
using IM.Application.IManager;
using IM.Core.Client;
using IM.Model.Entity;
using ReactiveUI;
using SqlSugar;
using System;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;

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
   

    public MainViewModel(INavigationService navigationService,IUserManager userManager)
    {
        _navigationService = navigationService;

        CurrentPage = _navigationService.NavigateTo<UserChatControlViewModel>();
        _userManager= userManager;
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


    }


}
