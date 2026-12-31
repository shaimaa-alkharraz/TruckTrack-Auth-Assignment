
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Service
{
    public interface INotificationService
    {
        Task CreateAsync(
            int userId,
            string title,
            string message,
            string? link = null
        );

        Task<List<Notification>> GetMyNotificationsAsync(int userId);

        Task<int> GetUnreadCountAsync(int userId);

        Task MarkAsReadAsync(int notificationId, int userId);
    }
}
