using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using AvaloniaClinet.ViewModels;
using System;

namespace AvaloniaClinet.Views;

public partial class MainWindow : Window
{
    
    public MainWindow()
    {    

     
        InitializeComponent();
    }
    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        
        //var loginWindow = new LoginWindow();
        //// 显示登录窗口并等待结果
        //var loginResult = await loginWindow.ShowDialog<string>(this);
        //if (loginResult == "Success") // 假设登录成功返回"Success"
        //{
        //    // 登录成功，正常显示主窗口
        //    this.Show();
        //}
        //else
        //{
        //    // 登录失败，关闭应用
        //    this.Close();
        //}
    }



}
