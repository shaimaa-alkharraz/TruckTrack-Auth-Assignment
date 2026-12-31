using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Mappings
{
    public static class UserMapping
    {
        public static UserListItemDto ToListItemDto(this User user)
        {
            return new UserListItemDto(
                Id: user.Id,
                FullName: user.FullName,
                Email: user.Email,
                PhoneNumber: user.PhoneNumber,
                RoleId: user.RoleId,
                Role: user.Role.Name,
                IsActive: user.IsActive
            );
        }

        public static UserDetailsDto ToDetailsDto(this User user)
        {
            return new UserDetailsDto(
                Id: user.Id,
                FullName: user.FullName,
                Email: user.Email,
                PhoneNumber: user.PhoneNumber,
                RoleId: user.RoleId,
                Role: user.Role.Name,
                IsActive: user.IsActive,
                PhotoUrl: user.PhotoUrl,
                LicenceNumber: user.LicenceNumber,
                LicenceExpiry: user.LicenceExpiry
            );
        }
    }
}