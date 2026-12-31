using Microsoft.AspNetCore.SignalR;
using TruckTrack.Core.DTOs.Alerts;
using TruckTrack.Core.Realtime;

namespace TruckTrack.Api.Hubs
{
    public class SignalRRealtimeNotifier(IHubContext<TrackingHub> hub) : IRealtimeNotifier
    {
        public Task BroadcastPingAsync(LivePingDto ping) =>
            hub.Clients.Group(TrackingHub.DispatchersGroup)
               .SendAsync("ReceivePing", ping);

        public Task BroadcastAlertAsync(AlertResponseDto alert) =>
            hub.Clients.Group(TrackingHub.DispatchersGroup)
               .SendAsync("ReceiveAlert", alert);
    }
}