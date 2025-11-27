using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface IReservationRepository
    {
        Task<BookReservation> CreateReservationAsync(Guid bookId, Guid memberId, Guid tenantId, string? notes = null);
        Task<BookReservation> CancelReservationAsync(Guid reservationId, Guid tenantId, string? reason = null);
        Task<BookReservation> FulfillReservationAsync(Guid reservationId, Guid tenantId);
        Task<IEnumerable<BookReservation>> GetMemberReservationsAsync(Guid memberId, Guid tenantId);
        Task<IEnumerable<BookReservation>> GetBookReservationsAsync(Guid bookId, Guid tenantId);
        Task<IEnumerable<BookReservation>> GetPendingReservationsAsync(Guid tenantId);
        Task<BookReservation?> GetReservationByIdAsync(Guid reservationId, Guid tenantId);
        Task<bool> HasActiveReservationAsync(Guid bookId, Guid memberId, Guid tenantId);
    }
}