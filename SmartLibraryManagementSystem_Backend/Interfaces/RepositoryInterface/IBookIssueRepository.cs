using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface IBookIssueRepository
    {
        Task<IEnumerable<BookIssue>> GetAllAsync();
        Task<IEnumerable<BookIssue>> GetAllAsync(Guid tenantId);
        Task<IEnumerable<BookIssue>> GetByUserIdAsync(Guid userId, Guid tenantId);
        Task<BookIssue?> GetByIdAsync(Guid id);
        Task<BookIssue?> GetActiveIssueByBookCopyIdAsync(Guid bookCopyId);
        Task<BookIssue> CreateAsync(BookIssue bookIssue);
        Task<BookIssue> UpdateAsync(BookIssue bookIssue);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<BookIssue>> GetOverdueIssuesAsync(Guid tenantId);
        Task<IEnumerable<BookIssue>> GetActiveIssuesAsync(Guid tenantId);
    }
}