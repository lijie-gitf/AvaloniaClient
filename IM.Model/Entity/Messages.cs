using IM.Model.Model;
using IM.Sqlsugar.Abstract;
using IMChat;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Model.Entity
{


    /// <summary>
    /// 消息表
    /// </summary>
    [Tenant("Message")]
    [SugarIndex("index_messages_sentTime", nameof(Messages.SentTime), OrderByType.Asc)]//设置索引
    public class Messages : Entity<long>
    {
        /// <summary>
        /// 消息唯一标识
        /// </summary>
        [SugarColumn(ColumnDataType="varchar(100)")]
       public string MessageId { get; set; }

        /// <summary>
        /// 会话id
        /// </summary>
       public string ConversationId { get; set; }

        /// <summary>
        /// 发送者用户id
        /// </summary>
        public long SenderId { get; set; }


        /// <summary>
        /// '消息类型：1-文本，2-图片，3-语音，4-视频，5-文件，6-位置，7-名片，8-系统消息'
        /// </summary>
        public IMChat.ChatMessageType Type { get; set; }


        /// <summary>
        /// 消息内容
        /// </summary>
        [SugarColumn(ColumnDataType = "text")]
        public string Content { get; set; }

        /// <summary>
        /// 消息内容摘要
        /// </summary>
        [SugarColumn(ColumnDataType = "varchar(500)")]
        public string ContentShort { get; set; }

        /// <summary>
        /// 是否加密0-否，1-是'
        /// </summary>
        public bool IsEncrypted { get; set; } = false;


        /// <summary>
        /// 引用的父消息id
        /// </summary>
        [SugarColumn(IsNullable =true)]
        public string ParentMessageId { get; set; }

        /// <summary>
        /// @的用户id
        /// </summary>
        [SugarColumn(IsJson =true,IsNullable = true)]
        public List<string> AtUsers { get; set; }=new List<string>();

        /// <summary>
        /// '扩展字段（存储位置、文件信息等）'
        /// </summary>
        [SugarColumn(IsJson = true,IsNullable =true)]

        public MessageMetadata? Metadata { get; set; }

        /// <summary>
        /// 是否已读
        /// </summary>
        public bool IsRead { get; set; } = false;

        /// <summary>
        /// 消息序号，用于排序
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public long? Seq { get; set; }


        /// <summary>
        /// 发送时间
        /// </summary>
       
        public long SentTime { get; set; }

        /// <summary>
        /// 已接收人数
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int ReceivedCount { get; set; }

        /// <summary>
        /// 已读人数
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int ReadCount { get; set; }

        /// <summary>
        /// 是否撤回
        /// </summary>
        public bool IsWithdrawn { get; set; } = false;

        /// <summary>
        /// 撤回时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? WithdrawnTime { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>

        public bool IsDeleted { get; set; } = false;
    }
}
