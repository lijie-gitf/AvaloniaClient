using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using AvaloniaClinet.ViewModels;

namespace AvaloniaClinet;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
       
    }
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (e.Source is Border border && border.Name== "topBorder")
        {
            this.BeginMoveDrag(e);
       
        }
       
    }
}