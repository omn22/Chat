using ChatApp.Application.DTOs;
using ChatApp.Application.Interfaces;
using ChatApp.Application.Response;
using ChatApp.Domain.Entities;
using ChatApp.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        public readonly IChatService _chatService;
        public ChatAppContext ChatMessage { get; set; }
        public ChatController(IChatService chatService, ChatAppContext chatMessage)
        {
            _chatService = chatService;
            ChatMessage = chatMessage;
        }

        [HttpGet]
        public async Task<ActionResult<RequestResponse<Chat>>> GetChatById(int Id)
        {
            var result = await _chatService.GetChatByIdAsync(Id);
            if (result.IsSuccess) return Ok(result);
            return BadRequest(result);
        }
        [HttpGet("get-chatId")]
        public async Task<ActionResult<RequestResponse<int>>> GetChatId(int userAId, int userBId)
        {
            var result = await _chatService.GetChatIDBySenderId_ReciverIDAsync(userAId, userBId);
            if (result.IsSuccess) return Ok(result);
            return BadRequest(result);
        }
        [HttpPost]
        public async Task<ActionResult<RequestResponse<int>>> CreatChat(int userAId, int userBId)
        {
            var result = await _chatService.StartChat(userAId, userBId);
            if (result.IsSuccess) return Ok(result);
            return BadRequest(result);
        }
        //[HttpGet]
        //public async Task<ActionResult<RequestResponse<Chat>>> GetChatByUserId(int UserId)
        //{
        //    var result = await _chatService.GetChatByUserId(UserId);
        //    if (result.IsSuccess) return Ok(result);
        //    return BadRequest(result);
        //}
        //for test
        //[HttpGet("test")]
        //public async Task<IActionResult> Test(int chatId)
        //{
        //    var chat = await ChatMessage.chats
        //        .Include(c => c.Massages)
        //        .FirstOrDefaultAsync(c => c.Id == chatId);

        //    return Ok(chat);
        //}
        //replace with SignalR
        //[HttpPost("start-chat")]
        //public async Task<ActionResult<RequestResponse<Chat>>> StartChat(ChatDTO dto)
        //{
        //    var result = await _chatService.StartChat(dto);
        //    if (result.IsSuccess) return Ok(result);
        //    return BadRequest(result);
        //}
    }
}
