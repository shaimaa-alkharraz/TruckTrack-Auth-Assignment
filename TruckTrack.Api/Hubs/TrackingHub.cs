using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace TruckTrack.Api.Hubs
{
    [Authorize(Roles = "Admin,Dispatcher")]
    public class TrackingHub : Hub
    {
        public const string DispatchersGroup = "dispatchers";

        public override async Task OnConnectedAsync()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, DispatchersGroup);
            await base.OnConnectedAsync();
        }
    }
}