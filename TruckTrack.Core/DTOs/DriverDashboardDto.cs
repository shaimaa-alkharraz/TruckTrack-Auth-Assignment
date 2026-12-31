namespace TruckTrack.Core.DTOs
{
    public record DriverDashboardDto(
        int TripsThisMonth,
        decimal OnTimeRate,
        int AlertsCount
    );
}