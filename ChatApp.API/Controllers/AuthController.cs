using ChatApp.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ChatApp.Application.Response;
using ChatApp.Application.DTOs;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ChatApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        public readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
           
        }
        [HttpPost]
        public async Task<ActionResult<RequestResponse<RegisterDTO>>> regester(RegisterDTO registerDTO)
        {
            var result = await _authService.Signin(registerDTO);
            if(result.IsSuccess) return Ok(result);
            return BadRequest(result);
        }

        [HttpPost("login")]
        public async Task<ActionResult<RequestResponse<LoginDTO>>> Login(LoginDTO loginDTO)
        {
            var result = await _authService.Login(loginDTO);
            if (result.IsSuccess) 
                return Ok(result);
            return BadRequest(result);
        }
        [HttpGet]
        public async Task <ActionResult<RequestResponse<IEnumerable<ViewUserDTO>>>> GetAll()
        {
            var result = await _authService.GetAllUser();
            if (result.IsSuccess)
                return Ok(result);
            return BadRequest(result);
        }
    }
}
