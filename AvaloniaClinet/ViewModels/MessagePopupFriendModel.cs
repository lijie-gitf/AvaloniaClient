using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public class MessagePopupFriendModel : MessagePopupBase
    {
        /// <summary>
        /// 唯一业务id
        /// </summary>
        private string _requestId;
        public string RequestId
        {
            get => _requestId;
            set => this.RaiseAndSetIfChanged(ref _requestId, value);
        }

        /// <summary>
        /// 申请人id
        /// </summary>
        private long _fromUserId;
        public long FromUserId
        {
            get => _fromUserId;
            set => this.RaiseAndSetIfChanged(ref _fromUserId, value);
        }

        /// <summary>
        /// 备注
        /// </summary>

        private string _note;

        public string Note
        {
            get => _note;
            set => this.RaiseAndSetIfChanged(ref _note, value);
        }
    }
}
