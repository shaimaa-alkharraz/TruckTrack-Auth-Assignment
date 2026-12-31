using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Mappings
{
    public static class ZoneMapping
    {
        // Convert Zone Entity to ZoneDto
        public static ZoneDto ToDto(this Zone zone)
        {
            return new ZoneDto
            {
                Id = zone.Id,
                CustomerId = zone.CustomerId,
                Name = zone.Name,
                Type = zone.Type,
                Latitude = zone.Latitude,
                Longitude = zone.Longitude,
                RadiusMeters = zone.RadiusMeters
            };
        }

        // Convert CreateZoneDto to Zone Entity
        public static Zone ToEntity(this CreateZoneDto dto)
        {
            return new Zone
            {
                CustomerId = dto.CustomerId,
                Name = dto.Name,
                Type = dto.Type,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                RadiusMeters = dto.RadiusMeters
            };
        }
    }
}