using Microsoft.AspNetCore.SignalR;
using SmartLibraryManagementSystem_Backend.Hubs;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class RealTimeService : IRealTimeService
    {
        private readonly IHubContext<LibraryHub> _hubContext;
        public RealTimeService(IHubContext<LibraryHub> hubContext)
        {
            _hubContext = hubContext;
        }
        public async Task NotifyBookAvailabilityChanged(string tenantId, Guid bookId, int availableCopies, int totalCopies)
        {
            await _hubContext.Clients.Group($"Library_{tenantId}")
                .SendAsync("BookAvailabilityChanged", new
                {
                    BookId = bookId,
                    AvailableCopies = availableCopies,
                    TotalCopies = totalCopies,
                    Timestamp = DateTime.UtcNow
                });
        }
        public async Task NotifyBookIssued(string tenantId, Guid bookId, string bookTitle, string userName)
        {
            await _hubContext.Clients.Group($"Library_{tenantId}")
                .SendAsync("BookIssued", new
                {
                    BookId = bookId,
                    BookTitle = bookTitle,
                    UserName = userName,
                    Timestamp = DateTime.UtcNow
                });
        }
        public async Task NotifyBookReturned(string tenantId, Guid bookId, string bookTitle, string userName)
        {
            await _hubContext.Clients.Group($"Library_{tenantId}")
                .SendAsync("BookReturned", new
                {
                    BookId = bookId,
                    BookTitle = bookTitle,
                    UserName = userName,
                    Timestamp = DateTime.UtcNow
                });
        }
    }
}