
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Mappings
{
    public static class TruckMappings
    {
        public static TruckResponseDto ToDto(this Truck truck)
        {
            return new TruckResponseDto
            {
                Id = truck.Id,
                PlateNumber = truck.PlateNumber,
                Model = truck.Model,
                CapacityTons = truck.CapacityTons,
                Status = truck.Status,
                PhotoUrl = truck.PhotoUrl
            };
        }

        public static Truck ToEntity(this CreateTruckDto dto)
        {
            return new Truck
            {
                PlateNumber = dto.PlateNumber.Trim(),
                Model = dto.Model.Trim(),
                CapacityTons = dto.CapacityTons,
                Status = TruckTrack.Core.Enums.TruckStatus.Available
            };
        }

        public static void UpdateFromDto(
            this Truck truck, UpdateTruckDto dto)
        {
            truck.PlateNumber = dto.PlateNumber.Trim();
            truck.Model = dto.Model.Trim();
            truck.CapacityTons = dto.CapacityTons;
            truck.Status = dto.Status;
        }
    }
}
