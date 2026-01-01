using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using System;

namespace AvaloniaClinet;

public partial class SettingsWindow : Window
{


    public SettingsWindow()
    {
        InitializeComponent();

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