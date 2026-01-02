using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using AvaloniaClinet.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace AvaloniaClinet;

public partial class SettingsWindow : Window
{


    readonly IServiceProvider _serviceProvider;
    public SettingsWindow()
    {
        _serviceProvider = App.ServiceProvider;
        InitializeComponent();
        var dataContext = _serviceProvider.GetRequiredService<SettingsWindowModel>();
        dataContext.CurrentPage = _serviceProvider.GetRequiredService<AccountStorageViewModel>();
        this.DataContext = dataContext;

    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        this.BeginMoveDrag(e);

        base.OnPointerPressed(e);
    }
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        this.Owner = null;
    }
}