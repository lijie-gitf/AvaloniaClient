using IM.Application.Dto;
using IM.Application.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Publishers
{
    /// <summary>
    /// 会话列表处理委托
    /// </summary>

    public delegate Task ConversationHandler(object obj, ConversationEventArgs eventArgs);

    /// <summary>
    /// 聊天消息处理委托
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="eventArgs"></param>
    /// <returns></returns>
    public delegate Task ChatMessageHandler(object obj, ChatMessageEventArgs<MessageBaseDto> eventArgs);



    /// <summary>
    /// 托盘消息处理事件参数
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="eventArgs"></param>
    /// <returns></returns>
    public delegate Task TrayIconMessageHandler(object obj, TrayIconMessageEventArgs eventArgs);


    /// <summary>
    /// 工具栏闪烁事件参数
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="eventArgs"></param>
    /// <returns></returns>
    public delegate Task ToolTaskMessageHandler(object obj, EventArgs eventArgs);

    /// <summary>
    /// 停止闪烁
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="eventArgs"></param>
    /// <returns></returns>
    public delegate Task StopIconFlickerHandler(object obj, EventArgs eventArgs);

    /// <summary>
    /// 好友申请回复
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="eventArgs"></param>
    /// <returns></returns>
    public delegate Task ReplyFriendEventHandler(object obj, ReplyFriendEventArgs eventArgs);

    /// <summary>
    /// 与ui相关的消息发布，这里指与聊天相关的消息
    /// </summary>
    public interface IChatMessagePublisher
    {
        /// <summary>
        /// 聊天消息发布
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task PushChatMessageAsync(MessageBaseDto dto);

        /// <summary>
        /// 会话列表消息发布
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>

        Task PushConversationAsync(ConversationListDto dto);

        /// <summary>
        /// 系统托盘消息发布
        /// </summary>
        /// <param name="trayIconMessageDto"></param>
        /// <returns></returns>


        Task PushTrayIconAsync(TrayIconMessageDto trayIconMessageDto);


        /// <summary>
        /// 工具栏闪烁事件发布
        /// </summary>
        /// <returns></returns>
        Task PushToolTaskMessageAsync();

        /// <summary>
        /// 停止闪烁
        /// </summary>
        /// <returns></returns>
        Task PushStopIconFlickerAsync();


        /// <summary>
        /// 发布好友申请回复
        /// </summary>
        /// <returns></returns>
        Task PushReplyFriendAsync(ReplyFriendDto dto);


        /// <summary>
        /// 订阅聊天处理消息
        /// </summary>
        /// <param name="handler"></param>
        /// <returns></returns>
        Task SubscribeChatMessage(ChatMessageHandler handler);


        /// <summary>
        /// 订阅会话列表处理
        /// </summary>
        /// <param name="handler"></param>
        /// <returns></returns>
        Task SubscribeConversation(ConversationHandler handler);


        /// <summary>
        /// 订阅托盘消息
        /// </summary>
        /// <returns></returns>
        Task SubscribeTrayIconMessage(TrayIconMessageHandler handler);

        /// <summary>
        /// 订阅工具栏闪烁
        /// </summary>
        /// <param name="handler"></param>
        /// <returns></returns>
        Task SubscribeToolTaskMessage(ToolTaskMessageHandler handler);

        /// <summary>
        /// 订阅停止闪烁
        /// </summary>
        /// <returns></returns>
        Task SubscribeStopIconFlicker(StopIconFlickerHandler handler);


        /// <summary>
        /// 订阅好友申请回复
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task SubscribeReplyFriend(ReplyFriendEventHandler  handler);
    }
}
