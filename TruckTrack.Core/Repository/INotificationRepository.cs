
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Repository
{
    public interface INotificationRepository
    {
        Task AddAsync(Notification notification);

        Task<List<Notification>> GetByUserIdAsync(int userId);

        Task<int> GetUnreadCountAsync(int userId);

        Task<Notification?> GetByIdAsync(int notificationId);

        Task SaveChangesAsync();
    }
}
