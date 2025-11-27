namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface IRealTimeService
    {
        Task NotifyBookAvailabilityChanged(string tenantId, Guid bookId, int availableCopies, int totalCopies);
        Task NotifyBookIssued(string tenantId, Guid bookId, string bookTitle, string userName);
        Task NotifyBookReturned(string tenantId, Guid bookId, string bookTitle, string userName);
    }
}