using ChatApp.Application.DTOs;
using ChatApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Application.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<Chat> GetChatWithMessagesByIdAsync(int chatId);
        Task<Chat> GetChatByUserIdAsync(int UserUd);
        Task<Chat> StartChat(ChatDTO chatDTO);
        Task<T> SaveChangesAsync(T entity);
        IQueryable<T> GetAll(Expression<Func<T, bool>>? filter = null);
    }
}
