using Avalonia;
using Avalonia.Controls;
using AvaloniaClinet.Service;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.Reactive;


namespace AvaloniaClinet.ViewModels;

public  class MainViewModel : ViewModelBase
{




    private string _teststr = "123";

    public string Teststr
    {
        get => _teststr;
        set => this.RaiseAndSetIfChanged(ref _teststr, value);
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


    public ReactiveCommand<Unit,Unit> NavigateToHomeCommand { get; }
    public ReactiveCommand<Unit,Unit> NavigateToSettingsCommand { get; }

    /// <summary>
    /// 会话列表集合
    /// </summary>
    public ObservableCollection<ConversationListViewModel> ConversationsMessages { get; } = new ObservableCollection<ConversationListViewModel>();

    public ContentControl ContentControl { get; set; }


    readonly INavigationService _navigationService;
    public MainViewModel(INavigationService navigationService)
    {
        _navigationService= navigationService;



        NavigateToHomeCommand = ReactiveCommand.Create(() => {
            _navigationService._contentHost = ContentControl;
            _navigationService.NavigateTo<Page1>();
        });
        NavigateToSettingsCommand = ReactiveCommand.Create(() =>
        {
            _navigationService._contentHost = ContentControl;
            _navigationService.NavigateTo<Page2>();
        });
        ConversationsMessages.Add(new ConversationListViewModel { UserId = 0, Name = "张三", AvatarText = "头像", LastTime = DateTime.Now, LastMessage = "消息1" });

        ConversationsMessages.Add(new ConversationListViewModel { UserId = 1, Name = "李四", AvatarText = "头像", LastTime = DateTime.Now, LastMessage = "消息1" });

        ConversationsMessages.Add(new ConversationListViewModel { UserId = 2, Name = "王五", AvatarText = "头像", LastTime = DateTime.Now, LastMessage = "消息1" });

      
    }





}
