using AvaloniaClinet.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Const
{
    public class ConnectionString
    {
        /// <summary>
        /// 消息db连接字符串
        /// </summary>
        public static string MessageConnectionString = $"DataSource={Path.Combine(Directory.GetCurrentDirectory(), "{0}", "message.db")}";


        /// <summary>
        /// 会话db连接字符串
        /// </summary>
        public static string SessionConnectionString = $"DataSource={Path.Combine(Directory.GetCurrentDirectory(), "{0}", "session.db")}";
    }
}
