using Avalonia.Threading;
using AvaloniaClinet.Common;
using IM.Core.Events;
using Prism.Events;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public class LoginWindowModel : ViewModelBase, IDisposable
    {
        public IRegionManager _regionManager { get; }
        private SubscriptionToken? _navigationSubscription;
        public LoginWindowModel(IRegionManager regionManager, IEventAggregator eventAggregator)
        {
            _regionManager = regionManager;
         
            _navigationSubscription = eventAggregator.GetEvent<RegionNavigationEvent>().Subscribe(LoginNavigation);//登录设置改变后重新导航到登录
        }

        private void LoginNavigation(IM.Core.Events.RegionNavigationEventArgs obj)
        {
            Dispatcher.UIThread.Post(() =>
            {
                _regionManager.RequestNavigate(RegionNames.LoginRegion, obj.ViewName, obj.Parameters);
            });
        }

        private bool _isDisposed = false;

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_isDisposed)
            {
                if (disposing)
                {
                    // 释放托管资源
                    _navigationSubscription?.Dispose();
                }

                _isDisposed = true;
            }
        }
        /// <summary>
        /// 析构函数，作为安全网
        /// </summary>
        ~LoginWindowModel()
        {
            Dispose(false);
        }
    }
}
