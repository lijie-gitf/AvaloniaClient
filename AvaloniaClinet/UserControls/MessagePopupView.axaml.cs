using Avalonia.Controls;
using Avalonia.Threading;
using AvaloniaClinet.Common;
using AvaloniaClinet.ViewModels;
using AvaloniaClinet.Views;
using IM.Application.Publishers;
using Prism.Ioc;
using Prism.Navigation;
using Prism.Navigation.Regions;
using System;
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