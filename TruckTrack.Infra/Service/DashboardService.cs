
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Repository;
using TruckTrack.Core.Service;
using static TruckTrack.Core.DTOs.DashboardSummaryDto;

namespace TruckTrack.Infra.Service
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _repository;

        public DashboardService(IDashboardRepository repository)
        {
            _repository = repository;
        }

        // 1. Dashboard Summary
        public async Task<DashboardSummaryDto> GetSummaryAsync()
        {
            var now = DateTime.UtcNow;

            var today = now.Date;
            var tomorrow = today.AddDays(1);
            var last30Days = now.AddDays(-30);

            var trucksOnRoad =
                await _repository.CountTrucksOnRoadAsync();

            var tripsToday =
                await _repository.CountTripsTodayAsync(
                    today, tomorrow);

            var deliveryStats =
                await _repository.GetDeliveryStatsAsync(
                    last30Days, now);

            var openAlerts =
                await _repository.CountOpenAlertsAsync();

            var onTimeRate = deliveryStats.Total == 0
                ? 0m
                : Math.Round(
                    deliveryStats.OnTime * 100m /
                    deliveryStats.Total,
                    2);

            return new DashboardSummaryDto
            {
                TrucksOnRoad = trucksOnRoad,
                TripsToday = tripsToday,
                OnTimeRate = onTimeRate,
                OpenAlerts = openAlerts
            };
        }

        // 2. Trips Per Day - Last 14 Days
        public async Task<List<TripsPerDayDto>> GetTripsPerDayAsync()
        {
            var today = DateTime.UtcNow.Date;
            var fromUtc = today.AddDays(-13);
            var toUtc = today.AddDays(1);

            var data = await _repository.GetTripsPerDayAsync(
                fromUtc, toUtc);

            var counts = data.ToDictionary(
                x => x.Date.Date,
                x => x.Count);

            return Enumerable.Range(0, 14)
                .Select(i =>
                {
                    var day = fromUtc.AddDays(i);

                    return new TripsPerDayDto(
                        day,
                        counts.GetValueOrDefault(day));
                })
                .ToList();
        }

        // 3. Alerts By Type - Last 30 Days
        public async Task<List<AlertsByTypeDto>> GetAlertsByTypeAsync()
        {
            var now = DateTime.UtcNow;

            return await _repository.GetAlertsByTypeAsync(
                now.AddDays(-30),
                now);
        }

        // 4. Driver Dashboard
        public async Task<DriverDashboardDto> GetDriverDashboardAsync(
            int driverId)
        {
            var now = DateTime.UtcNow;

            var monthStart = new DateTime(
                now.Year,
                now.Month,
                1,
                0, 0, 0,
                DateTimeKind.Utc);

            var nextMonth = monthStart.AddMonths(1);

            var trips =
                await _repository.CountDriverTripsAsync(
                    driverId,
                    monthStart,
                    nextMonth);

            var (total, onTime) =
                await _repository.GetDriverDeliveryStatsAsync(
                    driverId,
                    monthStart,
                    nextMonth);

            var alerts =
                await _repository.CountDriverAlertsAsync(driverId);

            var onTimeRate = total == 0
                ? 0m
                : Math.Round(
                    onTime * 100m / total,
                    2);

            return new DriverDashboardDto(
                trips,
                onTimeRate,
                alerts);
        }
    }
}
