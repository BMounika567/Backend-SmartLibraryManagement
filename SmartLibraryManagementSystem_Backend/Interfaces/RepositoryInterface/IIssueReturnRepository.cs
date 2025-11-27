using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface IIssueReturnRepository
    {
        Task<BookIssue> IssueBookAsync(Guid bookCopyId, Guid memberId, DateTime dueDate, Guid tenantId, string? notes = null);
        Task<BookIssue> ReturnBookAsync(Guid bookCopyId, Guid tenantId, string? notes = null);
        Task<BookIssue> RenewBookAsync(Guid issueId, DateTime newDueDate, Guid tenantId, string? notes = null);
        Task<IEnumerable<BookIssue>> GetMemberCurrentIssuesAsync(Guid memberId, Guid tenantId);
        Task<IEnumerable<BookIssue>> GetOverdueBooksAsync(Guid tenantId);
        Task<IEnumerable<BookIssue>> GetBooksDueSoonAsync(Guid tenantId, int daysAhead);
        Task<BookIssue?> GetActiveIssueByBarcodeAsync(string barcode, Guid tenantId);
        Task<BookIssue?> GetIssueByIdAsync(Guid issueId, Guid tenantId);
    }
}