using Microsoft.AspNetCore.SignalR;
namespace SmartLibraryManagementSystem_Backend.Hubs
{
    public class LibraryHub : Hub
    {
        public async Task JoinLibraryGroup(string tenantId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Library_{tenantId}");
        }
        public async Task LeaveLibraryGroup(string tenantId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Library_{tenantId}");
        }
    }
}