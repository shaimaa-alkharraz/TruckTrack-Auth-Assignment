namespace TruckTrack.Core.DTOs.Profile
{
    public record ProfileResponseDto(
        int Id,
        string FullName,
        string Email,
        string PhoneNumber,
        string Role,
        string? PhotoUrl,
        string? LicenceNumber,
        DateOnly? LicenceExpiry,
        bool MustChangePassword
        );
}
