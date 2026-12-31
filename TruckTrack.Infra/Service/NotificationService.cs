
using TruckTrack.Core.Entities;
using TruckTrack.Core.Repository;
using TruckTrack.Core.Service;
using static TruckTrack.Core.Exceptions.AppExceptions;

namespace TruckTrack.Infra.Service
{
    public class NotificationService(
        INotificationRepository notificationRepo
    ) : INotificationService
    {
        // Create a notification for a specific user
        public async Task CreateAsync(
            int userId,
            string title,
            string message,
            string? link = null)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Link = link,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            await notificationRepo.AddAsync(notification);
            await notificationRepo.SaveChangesAsync();
        }

        // Get all notifications for the current user
        public async Task<List<Notification>> GetMyNotificationsAsync(int userId)
        {
            return await notificationRepo.GetByUserIdAsync(userId);
        }

        // Get unread notifications count
        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await notificationRepo.GetUnreadCountAsync(userId);
        }

        // Mark a notification as read
        public async Task MarkAsReadAsync(int notificationId, int userId)
        {
            var notification = await notificationRepo.GetByIdAsync(notificationId)
                ?? throw new NotFoundException("Notification was not found.");

            if (notification.UserId != userId)
                throw new NotFoundException("Notification was not found.");

            notification.IsRead = true;

            await notificationRepo.SaveChangesAsync();
        }
    }
}
