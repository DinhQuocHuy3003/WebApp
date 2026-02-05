using ChatAppServer.Application.DTOs;
using ChatAppServer.Application.Responses;

namespace ChatAppServer.Application.IServices
{
    public interface IAuthService
    {
        Task<ApiResponse> LoginAsync(LoginDTO dto);
    }
}
