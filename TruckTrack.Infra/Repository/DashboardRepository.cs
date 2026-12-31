
using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Repository;
using TruckTrack.Infra.Data;
using static TruckTrack.Core.DTOs.DashboardSummaryDto;

namespace TruckTrack.Infra.Repository
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly AppDbContext _context;

        public DashboardRepository(AppDbContext context)
        {
            _context = context;
        }

        // 1. Dashboard Summary

        public async Task<int> CountTrucksOnRoadAsync()
        {
            return await _context.Trips
                .AsNoTracking()
                .Where(t =>
                    t.Status == TripStatus.InTransit &&
                    t.TruckId.HasValue)
                .Select(t => t.TruckId)
                .Distinct()
                .CountAsync();
        }

        public async Task<int> CountTripsTodayAsync(
            DateTime startUtc,
            DateTime endUtc)
        {
            return await _context.Trips
                .AsNoTracking()
                .CountAsync(t =>
                    t.PlannedStart >= startUtc &&
                    t.PlannedStart < endUtc);
        }

        public async Task<(int Total, int OnTime)> GetDeliveryStatsAsync(
            DateTime fromUtc,
            DateTime toUtc)
        {
            var deliveries = _context.Trips
                .AsNoTracking()
                .Where(t =>
                    t.DeliveredAt.HasValue &&
                    t.DeliveredAt.Value >= fromUtc &&
                    t.DeliveredAt.Value < toUtc &&
                    (t.Status == TripStatus.Delivered ||
                     t.Status == TripStatus.Completed));

            var total = await deliveries.CountAsync();

            var onTime = await deliveries.CountAsync(t =>
                t.DeliveredAt!.Value <= t.ExpectedArrival);

            return (total, onTime);
        }

        public async Task<int> CountOpenAlertsAsync()
        {
            return await _context.Alerts
                .AsNoTracking()
                .CountAsync(a =>
                    a.Status == AlertStatus.Open);
        }

        // 2. Trips Per Day


        public async Task<List<TripsPerDayDto>> GetTripsPerDayAsync(
            DateTime fromUtc,
            DateTime toUtc)
        {
            var data = await _context.Trips
                .AsNoTracking()
                .Where(t =>
                    t.DeliveredAt.HasValue &&
                    t.DeliveredAt.Value >= fromUtc &&
                    t.DeliveredAt.Value < toUtc)
                .GroupBy(t => t.DeliveredAt!.Value.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Count = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToListAsync();

            return data
                .Select(x => new TripsPerDayDto(
                    x.Date,
                    x.Count))
                .ToList();
        }


        // 3. Alerts By Type

        public async Task<List<AlertsByTypeDto>> GetAlertsByTypeAsync(
            DateTime fromUtc,
            DateTime toUtc)
        {
            var counts = await _context.Alerts
                .AsNoTracking()
                .Where(a =>
                    a.CreatedAt >= fromUtc &&
                    a.CreatedAt < toUtc)
                .GroupBy(a => a.Type)
                .Select(g => new
                {
                    Type = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            return counts
                .Select(x => new AlertsByTypeDto(
                    x.Type.ToString(),
                    x.Count))
                .ToList();
        }

        // 4. Driver Trips This Month

        public async Task<int> CountDriverTripsAsync(
            int driverId,
            DateTime fromUtc,
            DateTime toUtc)
        {
            return await _context.Trips
                .AsNoTracking()
                .CountAsync(t =>
                    t.DriverId == driverId &&
                    t.PlannedStart >= fromUtc &&
                    t.PlannedStart < toUtc);
        }

        // 5. Driver On-Time Delivery Statistics

        public async Task<(int Total, int OnTime)>
            GetDriverDeliveryStatsAsync(
                int driverId,
                DateTime fromUtc,
                DateTime toUtc)
        {
            var deliveries = _context.Trips
                .AsNoTracking()
                .Where(t =>
                    t.DriverId == driverId &&
                    t.DeliveredAt.HasValue &&
                    t.DeliveredAt.Value >= fromUtc &&
                    t.DeliveredAt.Value < toUtc &&
                    (t.Status == TripStatus.Delivered ||
                     t.Status == TripStatus.Completed));

            var total = await deliveries.CountAsync();

            var onTime = await deliveries.CountAsync(t =>
                t.DeliveredAt!.Value <= t.ExpectedArrival);

            return (total, onTime);
        }

        // 6. Driver Alerts

        public async Task<int> CountDriverAlertsAsync(int driverId)
        {
            return await _context.Alerts
                .AsNoTracking()
                .CountAsync(a =>
                    a.Trip.DriverId == driverId);
        }
    }
}
