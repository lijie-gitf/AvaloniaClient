using IM.Core.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Manager
{
    public class ConnectionManager : BindableBase, IConnection
    {
        public Connect IsConnected { get; private set; }

        public ConnectionManager(IEventAggregator eventAggregator)
        {
            IsConnected = new Connect();

            eventAggregator.GetEvent<ConnectEvent>().Subscribe(c => { 
                IsConnected.IsConnected = c; 
            
            });
        }
    }
}
