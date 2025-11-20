using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using AvaloniaClinet.ViewModels;
using DynamicData;
using ReactiveUI;
using System;
using System.Collections.Generic;

namespace AvaloniaClinet.Views;

public partial class MainView : UserControl
{


    public MainView()
    {
        InitializeComponent();


    }

    private void Image_Tapped(object sender, TappedEventArgs e)
    {
        Console.WriteLine("图片点击");
        // 处理点击逻辑
        // 例如，执行某个命令或进行页面导航
    }



}
