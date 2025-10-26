using ChatApp.Application.DTOs;
using ChatApp.Application.Interfaces;
using ChatApp.Application.Response;
using ChatApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace ChatApp.Application.Services
{
    public class AuthService : IAuthService
    {
        readonly UserManager<User> _userManager;
        public AuthService(UserManager<User> userManager)
        {
           _userManager = userManager;
        }
        public async Task<RequestResponse<RegisterDTO>> Signin(RegisterDTO user)
        {
            var User = await _userManager.FindByEmailAsync(user.Email);
            if (User != null) 
                return RequestResponse<RegisterDTO>.Failure(ErrorCode.Userexist, "User already exists , please take onther email");
           
            var NewUser = new User
            {
                UserName = user.UserName,
                FullName= user.FullName,
                Email = user.Email,         //========> change with mapper
            };
            var result = await _userManager.CreateAsync(NewUser, user.Password);
            if (result.Succeeded) return RequestResponse<RegisterDTO>.Success(user, "user is created");
            return RequestResponse<RegisterDTO>.Failure(ErrorCode.Userexist, string.Join(", ", result.Errors.Select(e => e.Description)));
        }
        public async Task<RequestResponse<LoginDTO>> Login(LoginDTO user)
        {
            bool VaildMail = new EmailAddressAttribute().IsValid(user.UserNameOrEmail);
            var User = VaildMail 
                ? await _userManager.FindByEmailAsync(user.UserNameOrEmail)
                : await _userManager.FindByNameAsync(user.UserNameOrEmail);
            if (User != null)
            {

                var IsPasswordCorrect = await _userManager.CheckPasswordAsync(User, user.Password);
                if (IsPasswordCorrect)
                {
                    var userloged = new LoginDTO
                    {
                        Id = User.Id,
                        UserNameOrEmail= User.UserName,
                    };
                    return RequestResponse<LoginDTO>.Success(userloged, "login success");
                    
                }
                else return RequestResponse<LoginDTO>.Failure(ErrorCode.IncorrectPassword, "incorrect password");
            }
            return RequestResponse<LoginDTO>.Failure(ErrorCode.UserNotFound, "your email or username is not found");
        }
        public async Task<RequestResponse<IEnumerable<ViewUserDTO>>> GetAllUser()
        {
            var users = await _userManager.Users
               .Select(u => new ViewUserDTO
               {
                    Id= u.Id,
                    UserName = u.UserName,
                    FullName = u.FullName
               }).ToListAsync();
            if (users.Any())
                return RequestResponse<IEnumerable<ViewUserDTO>>.Success(users);
            else return RequestResponse<IEnumerable<ViewUserDTO>>.Failure(ErrorCode.NoUsers,"their no users");
        }
    }
}
