using ChatAppServer.Application.DTOs;
using ChatAppServer.Application.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ChatAppServer.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConversationController : ControllerBase
    {
        private readonly IConversationService _service;

        public ConversationController(IConversationService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateConversation(ConversationDTO dto)
        {
            var result = await _service.CreateConversationAsync(dto);
            return Ok(result);
        }
    }
}
