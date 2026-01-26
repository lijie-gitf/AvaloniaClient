using IM.Application.Dto;
using IM.Application.IManager;
using IM.Application.Inputs;
using IM.Application.IServices;
using IM.Core.Helper;
using IM.Core.Protobuf;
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
            _userManager= userManager;
        }
        public async Task<MessageAckDto> SendMessageAsync(ChatMessageInput input, string receiverUserId)
        {
            MessageAckDto messageAckDto = new MessageAckDto();
            switch (input.Type)
            {
                case MessageType.ChatMs:
                    var textInput = (TextMessageInput)input;
                    var textMsg = new TextMessage
                    {
                        Content = textInput.Text,
                        SenderId= _userManager.UserInfo.UserId.ToString(),
                        SenderName= _userManager.UserInfo.UserName,
                        ReceiverId= receiverUserId

                    };
                    var packet = ImPacketBuilder.BuildTextMessage(_userManager.UserInfo.UserId.ToString(),receiverUserId,textInput.Text);
                    var msgAck =await _messageHelper.SendMessageWithResponse<MessageAck>(packet);
                    messageAckDto.Success = msgAck.Success;
                    messageAckDto.ErrorMessage= msgAck.ErrorMessage;
                    messageAckDto.MessageId= msgAck.MessageId;
                    break;
            }
            return messageAckDto;
        }
    }
}
