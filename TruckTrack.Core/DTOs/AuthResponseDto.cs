
namespace TruckTrack.Core.DTOs
{
    public record AuthResponseDto(
        string AccessToken,
        string TokenType,
        DateTime ExpiresAt,
        int UserId,
        string FullName,
        string Email,
        string Role,
        bool MustChangePassword
    );
}
