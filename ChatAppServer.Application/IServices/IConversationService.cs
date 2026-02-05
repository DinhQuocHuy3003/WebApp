using ChatAppServer.Application.DTOs;
using ChatAppServer.Application.Responses;

namespace ChatAppServer.Application.IServices
{
    public interface IConversationService
    {
        Task<ApiResponse> CreateConversationAsync(ConversationDTO dto);
    }
}
