using TruckTrack.Core.DTOs.Alerts;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Repository
{
    public interface IAlertsRepository
    {
        Task<(List<Alert> Items, int TotalCount)> GetAllAsync(AlertListQuery query);
        Task<bool> ExistsRecentOpenAsync(int tripId, AlertType type, DateTime since);
        Task AddAsync(Alert alert);
        Task SaveChangesAsync();
        Task<Alert?> GetByIdAsync(int id);
        Task<bool> HasRecentAsync(int tripId, AlertType type, DateTime since);

    }
}
