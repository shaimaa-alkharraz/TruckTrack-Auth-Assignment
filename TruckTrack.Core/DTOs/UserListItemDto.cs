using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.DTOs
{
    public record UserListItemDto(
        int Id,
        string FullName,
        string Email,
        string PhoneNumber,
        int RoleId,
        string Role,
        bool IsActive
    );
}