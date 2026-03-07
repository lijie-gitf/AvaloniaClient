using Avalonia.Threading;
using IM.Application.Dto;
using IM.Application.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Publishers
{
   
    public class ChatMessagePublisher : IChatMessagePublisher
    {
        #region 事件
        /// <summary>
        /// 添加会话
        /// </summary>
        private event ConversationHandler ConversationEvent;

        /// <summary>
        /// 薪资聊天消息
        /// </summary>
        private event ChatMessageHandler ChatMessageEvent;


        /// <summary>
        /// 托盘消息
        /// </summary>

        private event TrayIconMessageHandler TrayIconMessageEvent;

        /// <summary>
        /// 工具栏提醒
        /// </summary>
        protected event ToolTaskMessageHandler ToolTaskMessageEvent;

        /// <summary>
        /// 停止闪烁
        /// </summary>
        protected event StopIconFlickerHandler StopIconFlickerMessageEvent;
        #endregion

        public async Task PushChatMessageAsync(MessageBaseDto dto)
        {
            if (ChatMessageEvent != null)
            {
               await ChatMessageEvent.Invoke(this, new ChatMessageEventArgs<MessageBaseDto> { Data = dto });
            }
           
        }

        public async Task PushConversationAsync(ConversationListDto dto)
        {
            if (ConversationEvent != null)
            {
                await ConversationEvent.Invoke(this,new ConversationEventArgs {Data=dto });
            }
        }

        public  Task PushTrayIconAsync(TrayIconMessageDto trayIconMessageDto)
        {
            if (TrayIconMessageEvent != null)
            {
                TrayIconMessageEvent.Invoke(this, new TrayIconMessageEventArgs { Data = trayIconMessageDto });
            }
            return Task.CompletedTask;
        }

        public Task PushToolTaskMessageAsync()
        {
            if (ToolTaskMessageEvent != null)
            {
                ToolTaskMessageEvent.Invoke(this,new EventArgs());


            }
            return Task.CompletedTask;
        }
        /// <summary>
        /// 停止闪烁
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Task PushStopIconFlickerAsync()
        {
            if (StopIconFlickerMessageEvent != null)
            {
                StopIconFlickerMessageEvent.Invoke(this,new EventArgs());
            }
            return Task.CompletedTask;
        }

        /// <summary>
        /// 订阅聊天处理消息
        /// </summary>
        /// <param name="handler"></param>
        /// <returns></returns>
        public Task SubscribeChatMessage(ChatMessageHandler handler)
        {
            ChatMessageEvent += handler;
            return Task.CompletedTask;
        }


        /// <summary>
        /// 订阅会话列表处理
        /// </summary>
        /// <param name="handler"></param>
        /// <returns></returns>
        public Task SubscribeConversation(ConversationHandler handler)
        {
            ConversationEvent += handler;
            return Task.CompletedTask;
        }


        /// <summary>
        /// 订阅托盘消息
        /// </summary>
        /// <returns></returns>
        public Task SubscribeTrayIconMessage(TrayIconMessageHandler handler)
        {
            TrayIconMessageEvent += handler;
            return Task.CompletedTask;
        }


        /// <summary>
        /// 订阅工具栏闪烁
        /// </summary>
        /// <param name="handler"></param>
        /// <returns></returns>
        public Task SubscribeToolTaskMessage(ToolTaskMessageHandler handler)
        { 
                  ToolTaskMessageEvent += handler;
                 return Task.CompletedTask;
        }



        /// <summary>
        /// 订阅停止闪烁
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Task SubscribeStopIconFlicker(StopIconFlickerHandler handler)
        {
            StopIconFlickerMessageEvent += handler;
            return Task.CompletedTask;
        }
    }
}
