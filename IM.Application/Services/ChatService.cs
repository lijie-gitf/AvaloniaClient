using IM.Application.Dto;
using IM.Application.IManager;
using IM.Application.Inputs;
using IM.Application.IServices;
using IM.Core.Helper;
using IM.Core.Protobuf;
using IM.Model.Entity;
using IM.Sqlsugar.Db;
using IMChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Services
{
    /// <summary>
    /// 聊天处理
    /// </summary>
    public class ChatService : IChatService
    {
        private readonly IMessageHelper _messageHelper;

        private readonly IUserManager _userManager;

        public ChatService(IMessageHelper messageHelper, IUserManager userManager) 
        {
            _messageHelper= messageHelper;
            _userManager = userManager;
        }
        public async Task<MessageAckDto> SendMessageAsync(ChatMessageInput input,long receiverId, string conversationId)
        {
            MessageAckDto messageAckDto = new MessageAckDto();
            try
            {
                switch (input.Type)
                {
                    case MessageType.ChatMs:
                        var textInput = (TextMessageInput)input;
                        MessageMetadata metadata = new MessageMetadata
                        {
                            Text = textInput.Text,
                        };
                        var messageId = (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).Ticks / TimeSpan.TicksPerMillisecond;
                        var packet = ImPacketBuilder.BuildChatMessage(_userManager.UserInfo.UserId, receiverId, _userManager.UserInfo.NickName, conversationId, messageId, ChatMessageType.Text, metadata);
                        var msgAck = await _messageHelper.SendMessageWithResponse<MessageAck>(packet);
                        messageAckDto.Success = msgAck.Success;
                        messageAckDto.ErrorMessage = msgAck.ErrorMessage;
                        messageAckDto.MessageId = msgAck.MessageId;
                        break;
                }

            }
            catch (Exception ex)
            {
                messageAckDto.Success = false;
            }
      
            return messageAckDto;
        }

    }
}
