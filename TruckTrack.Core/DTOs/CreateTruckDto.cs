
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs
{
    public class CreateTruckDto
    {
        public string PlateNumber { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public decimal CapacityTons { get; set; }
    }
}
