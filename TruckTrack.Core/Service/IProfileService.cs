using TruckTrack.Core.DTOs.Profile;

namespace TruckTrack.Core.Service
{
    public interface IProfileService
    {
        Task<ProfileResponseDto> GetMeAsync(int userId);
        Task<ProfileResponseDto> UpdateMeAsync(int userId, UpdateProfileDto profileDto);
        Task<ProfileResponseDto> UpdatePhotoAsync(int userId, Stream content, string fileName, long length);
    }
}
