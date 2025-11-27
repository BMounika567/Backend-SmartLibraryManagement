using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface IBookReturnRequestRepository
    {
        Task<IEnumerable<BookReturnRequest>> GetAllAsync(Guid tenantId);
        Task<BookReturnRequest?> GetByIdAsync(Guid id);
        Task<IEnumerable<BookReturnRequest>> GetByUserIdAsync(Guid userId, Guid tenantId);
        Task<BookReturnRequest> CreateAsync(BookReturnRequest request);
        Task<BookReturnRequest> UpdateAsync(BookReturnRequest request);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> HasActiveRequestAsync(Guid bookIssueId, Guid tenantId);
    }
}