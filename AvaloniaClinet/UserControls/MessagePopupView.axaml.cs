using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaClinet.Common;
using AvaloniaClinet.ViewModels;
using AvaloniaClinet.Views;
using IM.Application.Events;
using IM.Application.Publishers;
using IM.Core.Events;
using Prism.Events;
using Prism.Ioc;
using Prism.Navigation;
using Prism.Navigation.Regions;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AvaloniaClinet;

public partial class MessagePopupView : UserControl
{
    public MessagePopupView()
    {
        InitializeComponent();
        this.DataContext = App.Current.Container.Resolve<MessagePopupViewModel>();
    }
  

    private async void Item_PointerPressed(object? sender, Avalonia.Input.PointerPressedEventArgs e)
    {
     
        if (this.DataContext is MessagePopupViewModel viewModel)
        {
            if (e.Source is Control clickedControl)
            {
                if (clickedControl.DataContext is MessagePopupBase popupModel)
                {
            
                        switch (popupModel.MessageType)
                        {
                            case IMChat.MessageType.ChatMs:
                            var messagePupupModel = (MessagePopupModel)popupModel;
                            var userChatControlViewModel = App.Current.Container.Resolve<UserChatControlViewModel>();
                            if (userChatControlViewModel.ConversationsMessages.Any(x => x.ConversationId == messagePupupModel.ConversationId))
                            {
                                var currentConverstion = userChatControlViewModel.ConversationsMessages.FirstOrDefault(x => x.ConversationId == messagePupupModel.ConversationId);
                                var selectIndex = userChatControlViewModel.ConversationsMessages.IndexOf(currentConverstion);
                                if (selectIndex == userChatControlViewModel.SelectIndex)
                                {
                                    var eventAggregator = App.Current.Container.Resolve<IEventAggregator>();
                                    eventAggregator.GetEvent<UiEvent<SendMessageAfterEventArgs>>().Publish(new SendMessageAfterEventArgs
                                    {

                                    });//触发滚动到底部事件
                                }
                                else {
                                    currentConverstion.ChatSession.IsRecord = false;
                                    userChatControlViewModel.SelectIndex = selectIndex;
                                }
                               
                       
                            }
                            else { 
                             //从本地数据库查询出来再加入会话列表
                            }
                            viewModel.Messages.Remove(popupModel);
                            if (viewModel.Messages.Count <= 0)
                            {
                                var publisher = App.Current.Container.Resolve<IChatMessagePublisher>();
                                await publisher.PushStopIconFlickerAsync();
                         
                            }
                            
                            if (App.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktopLifetime)
                            {
                                var mainWindow = (Window)desktopLifetime.MainWindow!;
                                mainWindow.WindowState = GlobalState.Instance.LastWindowStateBeforeMinimized;
                                mainWindow?.Show();

                                mainWindow.Topmost = true;
                                mainWindow.Topmost = false;
                            }
                            break;
                            case IMChat.MessageType.Friend:
                                var replyFriendModel = popupModel as MessagePopupFriendModel;
                                var window = WindowHelper.GetOpeenActivate<ReplyFriendView>(App.Current.Container);
                                if (window != null)
                                {
                                    window.Close();
                                }
                                window = App.Current.Container.Resolve<CommonPopupWindow>();
                                window.Width = 250;
                                window.Height = 250;
                                window.Show();

                                window.Loaded += (s, e) =>
                                {

                                    RegionManager.UpdateRegions();

                                    var region = RegionManager.GetRegionManager(window);

                                    region.RequestNavigate(RegionNames.PopupRegion, nameof(ReplyFriendView), (x) =>
                                    {

                                    }, new NavigationParameters { { "pwin", window }, { "requestId", replyFriendModel.RequestId } });



                                };
                                var bl = await viewModel.ReadFriendRequestAsync(replyFriendModel.RequestId);
                                if (bl)
                                {
                                viewModel.Messages.Remove(replyFriendModel);
                                if (viewModel.Messages.Count <= 0)
                                {
                                    var publisher = App.Current.Container.Resolve<IChatMessagePublisher>();
                                    await publisher.PushStopIconFlickerAsync();
                                 
                                }

                            }

                                break;
                        }
                  
                   
   
                 

                }

            }
        }

      
    }
}