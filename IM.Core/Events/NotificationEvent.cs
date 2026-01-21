using Avalonia.Controls.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Events
{
    public class NotificationEvent : PubSubEvent<NotificationEventArgs>
    {
    }

    public struct NotificationEventArgs
    {
        public NotificationType Type { get; set; }
        public string Message { get; set; }
    }
}
