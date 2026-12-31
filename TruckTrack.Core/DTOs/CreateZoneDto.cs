
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs
{
  public class CreateZoneDto
    {
        public  int? CustomerId { get; set; }

        public string Name { get; set; } = string.Empty;

        public ZoneType Type { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public double RadiusMeters { get; set; }
    }
}
