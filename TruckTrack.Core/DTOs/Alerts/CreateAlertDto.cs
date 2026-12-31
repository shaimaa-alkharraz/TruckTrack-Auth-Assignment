using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs.Alerts
{
    public record CreateAlertDto(int TripId, AlertType Type);
}
