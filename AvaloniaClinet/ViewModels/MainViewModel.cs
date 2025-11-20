using Avalonia;
using Avalonia.Controls;
using AvaloniaClinet.Service;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    public MainViewModel(INavigationService navigationService)
    {
        _navigationService= navigationService;
        CurrentPage = _navigationService.NavigateTo<UserChatControlViewModel>();


        NavigateToEmailCommand = ReactiveCommand.Create(() => {

            CurrentPage= _navigationService.NavigateTo<Page1Model>();
        });
        NavigateToFileCommand = ReactiveCommand.Create(() =>
        {

            CurrentPage = _navigationService.NavigateTo<Page1Mode2>();
        });
        NavigateToChatCommand = ReactiveCommand.Create(() =>
        {

            CurrentPage = _navigationService.NavigateTo<UserChatControlViewModel>();
        });


    }





}
