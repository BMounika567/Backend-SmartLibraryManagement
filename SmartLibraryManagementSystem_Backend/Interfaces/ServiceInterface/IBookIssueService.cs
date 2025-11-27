using SmartLibraryManagementSystem_Backend.DTOs.BookIssue;
namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface IBookIssueService
    {
        Task<IEnumerable<BookIssueDto>> GetAllAsync();
        Task<IEnumerable<BookIssueDto>> GetAllAsync(Guid tenantId);
        Task<IEnumerable<BookIssueDto>> GetByUserIdAsync(Guid userId, Guid tenantId);
        Task<BookIssueDto> GetByIdAsync(Guid id);
        Task<BookIssueDto> CreateAsync(CreateBookIssueDto dto);
        Task<BookIssueDto> CreateAsync(CreateBookIssueDto dto, Guid tenantId, string issueType = "Direct");
        Task<BookIssueDto> IssueBookByBarcodeAsync(IssueBookByBarcodeDto dto, Guid tenantId);
        Task<BookIssueDto> ReturnBookAsync(ReturnBookDto dto);
        Task<BookIssueDto> UpdateAsync(UpdateBookIssueDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<BookIssueDto>> GetOverdueIssuesAsync(Guid tenantId);
        Task<IEnumerable<BookIssueDto>> GetActiveIssuesAsync(Guid tenantId);
        Task<object> GetUserStatisticsAsync(Guid userId, Guid tenantId);
    }
}