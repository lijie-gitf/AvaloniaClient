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
        this.BeginMoveDrag(e);



        base.OnPointerPressed(e);
    }
}