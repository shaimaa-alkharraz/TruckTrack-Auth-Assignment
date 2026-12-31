using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace TruckTrack.Core.DTOs
{
    public record UserDetailsDto(
        int Id,
        string FullName,
        string Email,
        string PhoneNumber,
        int RoleId,
        string Role,
        bool IsActive,
        string? PhotoUrl,
        string? LicenceNumber,
        DateOnly? LicenceExpiry
    );
}