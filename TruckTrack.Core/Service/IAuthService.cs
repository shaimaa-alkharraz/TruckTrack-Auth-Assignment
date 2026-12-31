using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Service
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task CreateAccountAsync(CreateAccountDto dto);
        Task RegisterAsync(RegisterDto dto);
        Task ChangePasswordAsync(int userId, ChangePasswordDto dto);
        Task ForgotPasswordAsync(ForgotPasswordDto dto);
        Task ResetPasswordAsync(ResetPasswordDto dto);
    }
}