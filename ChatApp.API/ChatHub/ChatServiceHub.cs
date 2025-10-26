using ChatApp.Application.Interfaces;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using ChatApp.Application.DTOs;
using ChatApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace ChatApp.API.ChatHub
{
    public class ChatServiceHub : Hub
    {
        private readonly IChatService _chatService;

        public ChatServiceHub(IChatService chatService)
        {
            _chatService = chatService;
        }
        //to stablish connection
        public override async Task OnConnectedAsync()
        {
            // Get userId from query string (sent from Angular)
            var httpContext = Context.GetHttpContext();
            var userId = httpContext?.Request.Query["userId"].ToString();

            if (!string.IsNullOrEmpty(userId))
            {
                Connection.UserConnections[userId] = Context.ConnectionId;
                Console.WriteLine($"User {userId} connected with ID: {Context.ConnectionId}");
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var httpContext = Context.GetHttpContext();
            var userId = httpContext?.Request.Query["userId"].ToString();

            if (!string.IsNullOrEmpty(userId))
            {
                Connection.UserConnections.Remove(userId);
                Console.WriteLine($"User {userId} disconnected");
            }

            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessageToUser(ChatMessageDto message)
        {
            // Instead of token, senderId is passed from client (Angular)
            if (message.SenderId == 0)
                return;

            var response = await _chatService.SendMessage(message);
            if (response.IsSuccess)
            {
                var connectionId = Connection.UserConnections
                    .FirstOrDefault(x => x.Key == response.Data.ReceiverId.ToString()).Value;

                if (!string.IsNullOrEmpty(connectionId))
                {
                    await Clients.Client(connectionId)
                        .SendAsync("ReceiveMessage", response.Data);
                }
            }
        }



    }
}
