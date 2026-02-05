using ChatAppServer.Application.DTOs;
using ChatAppServer.Application.IServices;
using Microsoft.AspNetCore.Mvc;

namespace ChatAppServer.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var result = await _service.LoginAsync(dto);
            return Ok(result);
        }
    }
}
