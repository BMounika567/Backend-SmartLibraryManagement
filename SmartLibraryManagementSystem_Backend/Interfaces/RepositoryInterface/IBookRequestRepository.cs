using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface IBookRequestRepository
    {
        Task<IEnumerable<BookRequest>> GetAllAsync(Guid tenantId);
        Task<IEnumerable<BookRequest>> GetByUserIdAsync(Guid userId, Guid tenantId);
        Task<BookRequest?> GetByIdAsync(Guid id);
        Task<BookRequest> CreateAsync(BookRequest bookRequest);
        Task<BookRequest> UpdateAsync(BookRequest bookRequest);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<BookRequest>> GetPendingRequestsAsync(Guid tenantId);
        Task<IEnumerable<BookRequest>> GetExpiredRequestsAsync(Guid tenantId);
        Task<bool> HasActiveRequestAsync(Guid userId, Guid bookId, Guid tenantId);
        Task<BookCopy?> GetAvailableBookCopyAsync(Guid bookId);
        Task<BookCopy> CreateBookCopyAsync(Guid bookId, Guid tenantId);
    }
}