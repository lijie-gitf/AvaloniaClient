using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaClinet.Common;
using AvaloniaClinet.ViewModels;
using AvaloniaClinet.Views;
using DynamicData;
using Microsoft.Extensions.DependencyInjection;
using Prism.Ioc;
using Prism.Navigation;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace AvaloniaClinet;

public partial class UserChatControlView : UserControl
{


 
    private ChatControlView _chatControlView;

    private UserChatControlViewModel _userChatControlViewModel;
    private IContainerProvider _containerProvider;

    public UserChatControlView()
    {
        InitializeComponent();
        _containerProvider = App.Current.Container;
        this.AttachedToVisualTree += OnAttachedToVisualTree;
        //_chatControlView = this.FindControl<ChatControlView>("ChatControlView");
        //InitSessionsTestData();



    }

    public void SetChatView(Control control)
    {
        _chatControlView = (ChatControlView)control;
    }

    private void OnAttachedToVisualTree(object sender, VisualTreeAttachmentEventArgs e)
    {
        // 找到消息列表框


        if (DataContext is ChatViewModel viewModel)
        {
            // 订阅消息集合变化事件，自动滚动到底部
            viewModel.CurrentSession.Messages.CollectionChanged += (s, args) =>
            {
                if (args.NewItems != null && args.NewItems.Count > 0)
                {
                    // 延迟执行以确保UI已更新
                    Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                    {

                    }, Avalonia.Threading.DispatcherPriority.Background);
                }
            };
        }
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var data = this.DataContext as UserChatControlViewModel;

        _userChatControlViewModel = this.DataContext as UserChatControlViewModel;
        var selectedItem = (sender as ListBox)?.SelectedItem as ConversationListViewModel;
        if (selectedItem != null)
        {
            if (data.CurrentPage != null)
            {

                data.CurrentPage = null;
            }
            if (_chatControlView != null)
            {

                _chatControlView = null;
            }
            _userChatControlViewModel.NavigateTo<ChatViewModel>();

            if (_userChatControlViewModel.ChatViewModel.CurrentSession == null)
            {
                _userChatControlViewModel.ChatViewModel.CurrentSession = selectedItem.ChatSession;
            }
            else
            {

                _userChatControlViewModel.ChatViewModel.CurrentSession = selectedItem.ChatSession;
            }
            if (selectedItem.ChatSession.Messages == null)
            {
                var messages= await _userChatControlViewModel.GetChatMessagesAsync(selectedItem.ConversationId);
                selectedItem.ChatSession.Messages =new System.Collections.ObjectModel.ObservableCollection<MessageViewModel> { messages };
            }
          

           
        }
    }
    //private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    //{


    //    // 获取当前选中的项，这里假设你的数据项是string类型


    //    var selectedItem = (sender as ListBox)?.SelectedItem as ConversationListViewModel;
    //    if (selectedItem != null)
    //    {
    //        _userChatControlViewModel = this.DataContext as UserChatControlViewModel;
    //        var chatView = _serviceProvider.GetRequiredService<ChatControlView>();
    //        var listBox = chatView.listBox;
    //        listBox.Opacity = 0;


    //        //要切换的会话
    //        var session = keyValuePairs[selectedItem.UserId];

    //        //当前的会话
    //        var currentSession = _userChatControlViewModel.ChatViewModel.CurrentSession;

    //        //如果当前会话为空，代表第一次进来，无需记录历史状态
    //        if (currentSession == null)
    //        {
    //            _userChatControlViewModel.NavigateTo<ChatViewModel>();
    //            if (session.MessageChange == null)
    //            {
    //                session.MessageChange = ScrollToLatestMessage;
    //            }

    //            _userChatControlViewModel.ChatViewModel.CurrentSession = session;
    //            _userChatControlViewModel.ChatViewModel.CurrentSession.IsRecord = true;

    //            ScrollToLatestMessage();//跳转到最底部

    //        }
    //        else
    //        {
    //            if (currentSession != session)
    //            {

    //                //保存历史会话信息
    //                SaveHistorySessionState(_userChatControlViewModel.ChatViewModel.CurrentSession, listBox);

    //                //跟新到新会话
    //               await SwitchSessionState(_userChatControlViewModel.ChatViewModel, session, listBox);


    //            }
    //        }



    //    }
    //}

    /// <summary>
    /// 分割线开始拖动
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void GridSplitter_DragStarted(object? sender, Avalonia.Input.VectorEventArgs e)
    {
       
         Console.WriteLine(leftBorder.Bounds.Width);
    }

    /// <summary>
    /// 分割线拖动中
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void GridSplitter_DragDelta(object? sender, Avalonia.Input.VectorEventArgs e)
    {
        //var splitter = sender as GridSplitter;
        //var grid = splitter?.Parent as Grid;
        //if (grid == null) return;

        //int colIndex = Grid.GetColumn(splitter) - 1;
        //if (colIndex < 0) return;
        //var col = grid.ColumnDefinitions[colIndex];

        //if (col.Width.Value >= col.MaxWidth)
        //{
        //    col.Width = new GridLength(col.MaxWidth);
        //}
        //else if (col.Width.Value <= col.MinWidth)
        //{
        //    col.Width = new GridLength(col.MinWidth);
        //}
        //Console.WriteLine(col.Width);
    }

    /// <summary>
    /// 分割线拖动完成
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void GridSplitter_DragCompleted(object? sender, Avalonia.Input.VectorEventArgs e)
    {

    }
    #region 辅助方法


 
    private void AddFriend_Click(object? sender, RoutedEventArgs e)
    {
        var manW = App.Current.Container.Resolve<MainWindow>();
        var regio1n = RegionManager.GetRegionManager(manW);
        if (!WindowHelper.OpenOrActivate<SearchFriendsView>(App.Current.Container))
        {
            var window = App.Current.Container.Resolve<CommonPopupWindow>();
            window.Width = 250;
            window.Height = 350;
            window.Show();
            window.Loaded += (s, e) =>
            {

                RegionManager.UpdateRegions();

                var region = RegionManager.GetRegionManager(window);

                region.RequestNavigate(RegionNames.PopupRegion, nameof(SearchFriendsView), (x) =>
                {

                }, new NavigationParameters { { "pwin", window } });
            };
        }


    }

    private void AddFriend_Click1(object? sender, RoutedEventArgs e)
    {
        var window = App.Current.Container.Resolve<CommonPopupWindow>();
        window.Width = 250;
        window.Height = 550;
        window.Show();
        window.Loaded += (s, e) =>
        {

            RegionManager.UpdateRegions();
            var region = RegionManager.GetRegionManager(window);
            window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            region.RequestNavigate(RegionNames.PopupRegion, nameof(UserRegisterView));
        };
    }



    #endregion
}