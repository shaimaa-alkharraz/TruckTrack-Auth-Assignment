using TruckTrack.Core.DTOs.Profile;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Mappings
{
    public static class ProfileMappings
    {
        public static ProfileResponseDto ToProfileDto(this User user)
        {
            return new ProfileResponseDto(
                user.Id,
                user.FullName,
                user.Email,
                user.PhoneNumber,
                user.Role.Name,
                user.PhotoUrl,
                user.LicenceNumber,
                user.LicenceExpiry,
                user.MustChangePassword
                );
        }
    }
}
