using ChatApp.Application.DTOs;
using ChatApp.Application.Response;
using ChatApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Application.Interfaces
{
    public interface IChatService
    {
        Task<RequestResponse<Chat>> GetChatByIdAsync(int Id);
        //  Task<RequestResponse<Chat>> GetChatByUserId(int UserId);
        Task<RequestResponse<int>> GetChatIDBySenderId_ReciverIDAsync(int Id,int id);

        Task<RequestResponse<int>> StartChat(int userAId, int userBId);
        Task<RequestResponse<ChatMessageDto>> SendMessage(ChatMessageDto message);
      
    }
}
