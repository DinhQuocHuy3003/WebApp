using ChatAppServer.Application.DTOs;
using ChatAppServer.Application.IServices;
using ChatAppServer.Application.Responses;

namespace ChatAppServer.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse> LoginAsync(LoginDTO dto)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                var user = await _unitOfWork.Users.GetAsync(x => x.UserName == dto.UserName && x.Password == dto.Password);
                if (user == null) return response.SetNotFound("User not found");
                return response.SetOk(user.UserId);
            }
            catch (Exception ex)
            {
                return response.SetBadRequest(message: ex.Message);
            }
        }
    }
}
