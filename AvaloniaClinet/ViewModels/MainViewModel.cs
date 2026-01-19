using Avalonia;
using AvaloniaClinet.Model;
using AvaloniaClinet.Service;
using IM.Model.Entity;
using ReactiveUI;
using SqlSugar;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels;

public class MainViewModel : ViewModelBase
{



    public int _count;
    public int Count
    {
        get => _count;
        set => this.RaiseAndSetIfChanged(ref _count, value);
    }

    public CornerRadius _borderCornerRadius = new CornerRadius(10, 10, 10, 10);
    public CornerRadius BorderCornerRadius
    {
        get => _borderCornerRadius;
        set => this.RaiseAndSetIfChanged(ref _borderCornerRadius, value);
    }

    public CornerRadius _rightBorderCornerRadius = new CornerRadius(10, 0, 0, 10);
    public CornerRadius RightBorderCornerRadius
    {
        get => _rightBorderCornerRadius;
        set => this.RaiseAndSetIfChanged(ref _rightBorderCornerRadius, value);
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

    private ViewModelBase _currentPgae;
    public ViewModelBase CurrentPage
    {
        get => _currentPgae;

        set => this.RaiseAndSetIfChanged(ref _currentPgae, value);

    }


    readonly INavigationService _navigationService;

    /// <summary>
    /// 数据库
    /// </summary>
    private ISqlSugarClient _sqlSugarClient;
    public MainViewModel(INavigationService navigationService, ISqlSugarClient sqlSugarClient)
    {
        _navigationService = navigationService;
        _sqlSugarClient= sqlSugarClient;
        InitDataBase();
        CurrentPage = _navigationService.NavigateTo<UserChatControlViewModel>();

        this.WhenAnyValue(x => x.CurrentPage)
            .Select(pageType => new LeftNavigationPageState
            {
                IsChatPage=CurrentPage is UserChatControlViewModel,
                IsEmailPage=CurrentPage is Page1Model,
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


    }

    #region
    /// <summary>
    /// 初始化数据库
    /// </summary>
    private void InitDataBase()
    {
        _sqlSugarClient.DbMaintenance.CreateDatabase();


        _sqlSugarClient.DbMaintenance.CreateDatabase();//建库
        _sqlSugarClient.CodeFirst.InitTables<Conversations>();//建表
        _sqlSugarClient.CodeFirst.InitTables<ConversationMembers>();//建表
        _sqlSugarClient.CodeFirst.InitTables<Test>();//建表
    }
    #endregion





}
