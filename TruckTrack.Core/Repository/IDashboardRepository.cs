
using static TruckTrack.Core.DTOs.DashboardSummaryDto;

namespace TruckTrack.Core.Repository
{
    public interface IDashboardRepository
    {
        Task<int> CountTrucksOnRoadAsync();

        Task<int> CountTripsTodayAsync(
            DateTime startUtc,
            DateTime endUtc);

        Task<(int Total, int OnTime)> GetDeliveryStatsAsync(
            DateTime fromUtc,
            DateTime toUtc);

        Task<int> CountOpenAlertsAsync();
        Task<List<TripsPerDayDto>> GetTripsPerDayAsync(
    DateTime fromUtc, DateTime toUtc);

        Task<List<AlertsByTypeDto>> GetAlertsByTypeAsync(
            DateTime fromUtc, DateTime toUtc);

        Task<int> CountDriverTripsAsync(
            int driverId, DateTime fromUtc, DateTime toUtc);

        Task<(int Total, int OnTime)> GetDriverDeliveryStatsAsync(
            int driverId, DateTime fromUtc, DateTime toUtc);

        Task<int> CountDriverAlertsAsync(int driverId);
    }
}
