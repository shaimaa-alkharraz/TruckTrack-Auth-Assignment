namespace TruckTrack.Core.DTOs.Profile
{
    public record UpdateProfileDto(
        string FullName,
        string PhoneNumber,
        string? LicenceNumber, 
        DateOnly? LicenceExpiry
        );
}
