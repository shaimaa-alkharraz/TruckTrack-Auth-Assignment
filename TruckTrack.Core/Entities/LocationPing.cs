namespace TruckTrack.Core.Entities;

public class LocationPing
{
    public long Id { get; set; }
    public int TripId { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public double SpeedKmh { get; set; }

    public DateTime RecordedAt { get; set; }

    public Trip Trip { get; set; } = null!;
}