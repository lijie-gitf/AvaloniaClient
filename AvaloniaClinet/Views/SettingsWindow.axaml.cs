using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using AvaloniaClinet.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Prism.Ioc;
using System;

namespace AvaloniaClinet;

public partial class SettingsWindow: Window
{


  //  readonly IContainerProvider _containerProvider;
    public SettingsWindow()
    {
      //  _containerProvider = App.Current.Container;
        InitializeComponent();
       // var dataContext = App.Current.Container.Resolve<SettingsWindowModel>();
        //dataContext.CurrentPage = App.Current.Container.Resolve<AccountStorageViewModel>();
        //this.DataContext = dataContext;

    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        if (e.Source is Border border && border.Name == "topBorder")
        {
            this.BeginMoveDrag(e);

        }

        base.OnPointerPressed(e);
    }
    private void CloseWindow(object sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is Window window)
        {
            window?.Close();
        }

    }
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        this.Owner = null;
    }
}