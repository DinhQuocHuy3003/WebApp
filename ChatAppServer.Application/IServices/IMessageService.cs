using ChatAppServer.Application.DTOs;
using ChatAppServer.Application.Responses;

namespace ChatAppServer.Application.IServices
{
    public interface IMessageService
    {
        Task<ApiResponse> CreateMessageAsync(MessageDTO dto);
    }
}
