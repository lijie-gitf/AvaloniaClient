using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Dto
{
    /// <summary>
    /// 会话列表
    /// </summary>
    public class ConversationListDto 
    {

        public string ConversationId { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string ServerCustomAvatar { get; set; }

        public string AvatarLocalPath { get; set; }
       

        /// <summary>
        /// 最新消息时间
        /// </summary>
        private DateTime _lastTime;

        public DateTime LastTime { get; set; }
       

        /// <summary>
        /// 最新消息
        /// </summary>
        private string _lastMessage;
        public string LastMessage { get; set; }
        


        /// <summary>
        /// 未读数量
        /// </summary>

        //private int _unreadCount;
        //public int UnreadCount
       
        /// <summary>
        /// 会话名称
        /// </summary>
        private string _name;

        public string Name { get; set; }
        
        /// <summary>
        /// 用户id
        /// </summary>
        private long _userId;

        public long UserId { get; set; }
      
        public ChatSessionDto ChatSession { get; set; }


    }
}
