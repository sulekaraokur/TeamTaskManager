using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace TeamTaskManager.API.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        // Clients connect and disconnect automatically.
        // We can use Clients.User(userId) to send messages to specific users.
        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(System.Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
}
