using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Model.Model
{
    /// <summary>
    /// 消息编辑历史
    /// </summary>
    public class MessageEditHistory
    {
        public DateTime EditTime { get; set; }
        public string? OldContent { get; set; }
        public string? NewContent { get; set; }
        public long EditorId { get; set; }
    }
}
