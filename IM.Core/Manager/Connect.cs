using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Manager
{
    public class Connect : BindableBase
    {
        private bool _isConnectted = false;
        public bool IsConnected
        {
            get => _isConnectted;
            set
            {
                if (SetProperty(ref _isConnectted, value))
                    ConnecttedChanged?.Invoke(value);
            }
        }

        public event Action<bool> ConnecttedChanged;//事件，连接成功的事件
    }
}
