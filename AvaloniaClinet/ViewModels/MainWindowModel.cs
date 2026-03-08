using AvaloniaClinet.Model;
using Prism.Ioc;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;

namespace AvaloniaClinet.ViewModels
{
    public class MainWindowModel : ViewModelBase
    {
        readonly IContainerProvider _containerProvider;
        public MainWindowModel(IContainerProvider containerProvider)
        {
            _containerProvider= containerProvider;
            var popupWindow = _containerProvider.Resolve<PopupHostWindow>();
            var popupModel = _containerProvider.Resolve<MessagePopupViewModel>();//托盘列表在初始的时候就设置好
            popupWindow.DataContext = popupModel;
        }

      
      
    
    }
}

