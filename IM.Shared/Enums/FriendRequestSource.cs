using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Shared.Enums
{

    public enum FriendRequestSource
    {
        Search = 0,         // 搜索添加
        QRCode = 1,         // 扫码添加
        GroupChat = 2,      // 群聊添加
        PhoneContact = 3,   // 手机联系人
        Recommend = 4,      // 系统推荐
        CardSharing = 5     // 名片分享
    }
}
