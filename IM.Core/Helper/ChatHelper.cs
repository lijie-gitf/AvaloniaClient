using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Core.Helper
{
    public class ChatHelper
    {

        /// <summary>
        /// 生成会话id
        /// </summary>
        /// <param name="conversationType"></param>
        /// <param name="userIdA"></param>
        /// <param name="userIdB"></param>
        /// <returns></returns>
        public static string GenerateConversationId(ConversationType conversationType, long senderId, long receiverId)
        {
            // 规则：将两个用户ID按固定顺序（如从小到大）排序后拼接
            long minId = Math.Min(senderId, receiverId);
            long maxId = Math.Max(senderId, receiverId);
            var conversationId = string.Empty;
            switch (conversationType)
            {
                case ConversationType.Single:
                    conversationId = $"single_{minId}_{maxId}";
                    break;
                case ConversationType.Group:
                    conversationId = $"group_{minId}_{maxId}";
                    break;

            }
            return conversationId;
        }
    }
}
