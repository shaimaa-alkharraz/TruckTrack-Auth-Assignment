namespace TruckTrack.Core.Realtime
{
    public record LivePingDto(
        int TripId,
        string TripReference,
        int TruckId,
        string PlateNumber,
        int DriverId,
        string DriverName,
        double Latitude,
        double Longitude,
        double SpeedKmh,
        DateTime RecordedAt
        );
}
