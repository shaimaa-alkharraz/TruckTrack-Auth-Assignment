using TruckTrack.Core.DTOs.Alerts;

namespace TruckTrack.Core.Realtime
{
    public interface IRealtimeNotifier
    {
        Task BroadcastPingAsync(LivePingDto ping);
        Task BroadcastAlertAsync(AlertResponseDto alert);
    }
}
