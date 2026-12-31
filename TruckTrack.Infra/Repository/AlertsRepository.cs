using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.DTOs.Alerts;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Repository;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repository
{
    public class AlertsRepository(AppDbContext db) : IAlertsRepository
    {
        public async Task<bool> ExistsRecentOpenAsync(int tripId, AlertType type, DateTime since)
        {
            return await db.Alerts.AnyAsync(a =>
                a.TripId == tripId &&
                a.Type == type &&
                a.Status == AlertStatus.Open &&
                a.CreatedAt > since);
        }

        public async Task AddAsync(Alert alert)
        {
            await db.Alerts.AddAsync(alert);
        }
        public async Task<(List<Alert> Items, int TotalCount)> GetAllAsync(AlertListQuery q)
        {
            var query = db.Alerts.AsNoTracking().AsQueryable();

            if (q.TripId.HasValue)
                query = query.Where(a => a.TripId == q.TripId.Value);
            if (q.Type.HasValue)
                query = query.Where(a => a.Type == q.Type.Value);
            if (q.Status.HasValue)
                query = query.Where(a => a.Status == q.Status.Value);

            var totalCount = await query.CountAsync();

            var desc = !string.Equals(q.SortDir, "asc", StringComparison.OrdinalIgnoreCase);

            IOrderedQueryable<Alert> ordered = (q.SortBy?.ToLower()) switch
            {
                "status" => desc ? query.OrderByDescending(a => a.Status)
                                 : query.OrderBy(a => a.Status),
                "type" => desc ? query.OrderByDescending(a => a.Type)
                                 : query.OrderBy(a => a.Type),
                _ => desc ? query.OrderByDescending(a => a.CreatedAt)
                                 : query.OrderBy(a => a.CreatedAt)
            };

            var items = await ordered
                .ThenByDescending(a => a.Id)
                .Skip((q.Page - 1) * q.PageSize)
                .Take(q.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Alert?> GetByIdAsync(int id)
        {
            return await db.Alerts.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task SaveChangesAsync()
        {
            await db.SaveChangesAsync();
        }
        public Task<bool> HasRecentAsync(int tripId, AlertType type, DateTime since)
    => db.Alerts.AnyAsync(a => a.TripId == tripId && a.Type == type && a.CreatedAt >= since);

    }
}
