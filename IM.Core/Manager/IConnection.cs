using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Manager
{
    public interface IConnection
    {
        public Connect IsConnected { get; }
    }
}
