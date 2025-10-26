using ChatApp.Application.DTOs;
using ChatApp.Application.Interfaces;
using ChatApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Infrastructure
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ChatAppContext _chatAppContext;
        private readonly DbSet<T> _dbSet;

        public Repository(ChatAppContext chatAppContext)
        {
            _chatAppContext = chatAppContext;
            _dbSet = _chatAppContext.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

       

        public async Task<Chat?> GetChatWithMessagesByIdAsync(int chatId)
        {
            return await _chatAppContext.chats
                .Include(c => c.Massages)
                .FirstOrDefaultAsync(c => c.Id == chatId);
        }
        public async Task<Chat> GetChatByUserIdAsync(int UserId)
        {

            var chat = await _chatAppContext.chats
               .FirstOrDefaultAsync(c => c.UserAId == UserId || c.UserBId == UserId);
            return chat;
                    
        }

        public async Task<Chat> StartChat(ChatDTO chatDTO)
        {
            var existingChat = await _chatAppContext.chats
           .Include(c => c.UserA)
           .Include(c => c.UserB)
           .Include(c => c.Massages)
           .FirstOrDefaultAsync(c =>
           (c.UserAId == chatDTO.UserAId && c.UserBId == chatDTO.UserBId) ||
           (c.UserAId == chatDTO.UserBId && c.UserBId == chatDTO.UserAId));

            return existingChat;
        }
       
        public async Task<T> SaveChangesAsync(T entity)
        {
             _chatAppContext.Set<T>().Add(entity); 
            await _chatAppContext.SaveChangesAsync(); 
            return entity; 
        
         }
        public IQueryable<T> GetAll(Expression<Func<T, bool>>? filter = null)
        {
            if (filter != null)
                return _dbSet.Where(filter); 
            else
                return _dbSet; 
        }
    }

}
