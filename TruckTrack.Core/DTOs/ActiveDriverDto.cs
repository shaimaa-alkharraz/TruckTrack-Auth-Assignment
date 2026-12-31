using System;

namespace TruckTrack.Core.DTOs
{
    public record ActiveDriverDto(
        int Id,
        string FullName,
        string PhoneNumber,
        DateOnly? LicenceExpiry
    );
}