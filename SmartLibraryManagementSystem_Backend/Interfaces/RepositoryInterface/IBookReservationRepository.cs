using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface IBookReservationRepository
    {
        Task<IEnumerable<BookReservation>> GetAllAsync();
        Task<IEnumerable<BookReservation>> GetAllAsync(Guid tenantId);
        Task<IEnumerable<BookReservation>> GetByUserIdAsync(Guid userId, Guid tenantId);
        Task<IEnumerable<BookReservation>> GetByBookIdAsync(Guid bookId, Guid tenantId);
        Task<BookReservation?> GetByIdAsync(Guid id);
        Task<BookReservation> CreateAsync(BookReservation reservation);
        Task<BookReservation> UpdateAsync(BookReservation reservation);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<BookReservation>> GetActiveReservationsAsync(Guid tenantId);
        Task<IEnumerable<BookReservation>> GetExpiredReservationsAsync(Guid tenantId);
        Task<BookReservation?> GetActiveReservationByUserAndBookAsync(Guid userId, Guid bookId);
    }
}