using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs.Alerts
{
    public record AlertResponseDto(
        int Id, 
        int TripId, 
        AlertType Type, 
        string Message,
        double Latitude,
        double Longitude, 
        AlertStatus Status, 
        DateTime CreatedAt,
        int? HandledById,
        string? ResolutionNote);
}
