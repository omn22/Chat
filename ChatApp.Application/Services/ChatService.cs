using ChatApp.Application.DTOs;
using ChatApp.Application.Interfaces;
using ChatApp.Application.Response;
using ChatApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Application.Services
{
    public class ChatService : IChatService
    {
        public readonly UserManager<User> _userManager;     
        public readonly IRepository<Chat> _chatRepository;
        public readonly IRepository<Massage> _MassageRepository;

        public ChatService(UserManager<User> userManager,IRepository<Chat> chatRepository, IRepository<Massage> massageRepository)
        {
            _userManager = userManager;
            _chatRepository = chatRepository;
            _MassageRepository = massageRepository;
        }
        public async Task<RequestResponse<Chat>> GetChatByIdAsync(int ChatId)
        {
            var chat = await _chatRepository.GetByIdAsync(ChatId);
            if (chat == null)
                return RequestResponse<Chat>.Failure(ErrorCode.ChatDoNotExist, "this chat do not exist");
            else
            {
                var result = await _chatRepository.GetChatWithMessagesByIdAsync(ChatId);
                return RequestResponse<Chat>.Success(result, "massage reterned ");
            }
        }

        public async Task<RequestResponse<int>> GetChatIDBySenderId_ReciverIDAsync(int AId, int BId)
        {
            var ChatID = _chatRepository.GetAll(c => c.UserBId == BId && c.UserAId == AId||
                                               c.UserBId==AId&&c.UserAId==BId).FirstOrDefault();
            if (ChatID == null)
                return RequestResponse<int>.Failure(ErrorCode.ChatDoNotExist, "this chat do not exist");
            return RequestResponse<int>.Success(ChatID.Id, "id exist "); 

           
        }

       

        public async Task<RequestResponse<ChatMessageDto>> SendMessage(ChatMessageDto message)
        {
            Chat? chat;

            if (message.ChatId == 0 && message.SenderId != 0 && message.ReceiverId != 0)
            {
                chat = _chatRepository.GetAll(c => (c.UserAId == message.SenderId && c.UserBId == message.ReceiverId) ||
                                                   (c.UserBId == message.SenderId && c.UserAId == message.ReceiverId))
                    .FirstOrDefault();

                if (chat == null)
                {
                    chat = new Chat()
                    {
                        UserAId = message.SenderId,
                        UserBId = message.ReceiverId
                    };
                    await _chatRepository.SaveChangesAsync(chat);
                  
                }

                message.ChatId = chat.Id;
            }
            else
            {
                chat = await _chatRepository.GetByIdAsync(message.ChatId);
                if (chat == null)
                    return RequestResponse<ChatMessageDto>.Failure(ErrorCode.ChatNotFound, "Chat not found");
            }

            var chatMessage = new Massage 
            { 
                MassageContant = message.Message,
                SenderId = message.SenderId,
                ReceiverId = message.ReceiverId,
                ChatId = chat.Id,
            };

            

            chatMessage.ReceiverId = chat.UserAId == message.SenderId ? chat.UserBId : chat.UserAId;

            chatMessage.ChatId = chat.Id;

            await _MassageRepository.SaveChangesAsync(chatMessage);

            return RequestResponse<ChatMessageDto>.Success(message, "Message sent successfully");
        }

        public async Task<RequestResponse<int>> StartChat(int userAId,int userBId)
        {
           
            var chat = _chatRepository.GetAll(c => (c.UserAId == userAId && c.UserBId == userBId) ||
                                                   (c.UserBId == userAId && c.UserAId == userBId)).FirstOrDefault();

            if (chat == null)
            {
                chat = new Chat()
                {
                    UserAId = userAId ,
                    UserBId = userBId
                };
                await  _chatRepository.SaveChangesAsync(chat);

                return RequestResponse<int>.Success(chat.Id, "chat created ");
            }
            else return RequestResponse<int>.Success(chat.Id, "id exist ");
        }





        //public async Task<RequestResponse<Chat>> GetChatByUserId(int UserId)
        //{
        //    var chat = await _chatRepository.GetChatByUserIdAsync(UserId);
        //    if (chat == null)
        //        return RequestResponse<Chat>.Failure(ErrorCode.ChatDoNotExist, "this chat do not exist");
        //    return RequestResponse<Chat>.Success(chat, "massage reterned ");
        //}
        //public async Task<RequestResponse<Chat>> StartChat(ChatDTO chatDTO)
        //{
        //   var result = await _chatRepository.StartChat(chatDTO);
        //    if (result != null) return RequestResponse<Chat>.Success(result, "massage reterned ");

        //        var newChat = new Chat
        //        {
        //            UserAId = chatDTO.UserAId,
        //            UserBId = chatDTO.UserBId
        //        };

        //        await _chatRepository.SaveChangesAsync(newChat);
        //        var chataftersend = await _chatRepository.StartChat(chatDTO);
        //    return RequestResponse<Chat>.Success(chataftersend, "chat started");

        //}

    }
}
