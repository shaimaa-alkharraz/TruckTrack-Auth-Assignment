using TruckTrack.Core.Entities;
using TruckTrack.Core.Repository;
using TruckTrack.Core.Service;

namespace TruckTrack.Infra.Service
{
    public class AlertService(
        IAlertsRepository alertRepository,
        IUserRepository userRepository,
        INotificationService notificationService
    ) : IAlertService
    {
        public async Task CreateAsync(Alert alert)
        {
            // Save the new alert
            await alertRepository.AddAsync(alert);

            // Get all active dispatchers
            var dispatchers =
                await userRepository.GetUsersByRoleAsync("Dispatcher");

            // Notify each dispatcher
            foreach (var dispatcher in dispatchers)
            {
                if (!dispatcher.IsActive)
                    continue;

                await notificationService.CreateAsync(
                    dispatcher.Id,
                    "New Alert",
                    alert.Message
                );
            
            }
        }
    }
}