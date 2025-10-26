using ChatApp.Application.DTOs;
using ChatApp.Application.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Application.Interfaces
{
    public interface IAuthService
    {
        Task<RequestResponse<RegisterDTO>> Signin(RegisterDTO user);
        Task<RequestResponse<LoginDTO>> Login(LoginDTO user);
        Task<RequestResponse<IEnumerable<ViewUserDTO>>> GetAllUser();
        
    }
}
