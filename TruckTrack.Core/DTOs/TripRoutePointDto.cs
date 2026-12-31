
namespace TruckTrack.Core.DTOs;

public class TripRoutePointDto
{
    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public double SpeedKmh { get; set; }

    public DateTime RecordedAt { get; set; }
}
