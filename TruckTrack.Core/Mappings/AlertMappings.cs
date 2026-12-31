using TruckTrack.Core.DTOs.Alerts;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Mappings
{
    public static class AlertMappings
    {
        public static AlertResponseDto ToDto(this Alert alert)
        {
            return new AlertResponseDto(
               alert.Id,
               alert.TripId,
               alert.Type,
               alert.Message,
               alert.Latitude,
               alert.Longitude,
               alert.Status,
               alert.CreatedAt,
               alert.HandledById,
               alert.ResolutionNote
                );
        }
    }
}
