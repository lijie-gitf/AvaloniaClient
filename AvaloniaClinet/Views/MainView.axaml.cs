using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaClinet.ViewModels;

namespace AvaloniaClinet.Views;

public partial class MainView : UserControl
{


    public MainView()
    {
        InitializeComponent();

    



        this.manViewBorder.PointerPressed += MainWindow_PointerPressed;
        this.leftBorder.PointerPressed += MainWindow_PointerPressed;
    }

    private void MainWindow_PointerPressed(object? sender, Avalonia.Input.PointerPressedEventArgs e)
    {
        if (e.Pointer.Type == Avalonia.Input.PointerType.Mouse && e.Source==sender)
        {
            var window = this.VisualRoot as Window;

            window.BeginMoveDrag(e);
        }
    }
}
