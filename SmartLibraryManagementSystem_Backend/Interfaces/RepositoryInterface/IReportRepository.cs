using SmartLibraryManagementSystem_Backend.DTOs;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface IReportRepository
    {
        Task<IEnumerable<PopularBookReportDto>> GetPopularBooksReportAsync(string tenantId, int limit = 10);
        Task<IEnumerable<ActiveUserReportDto>> GetActiveUsersReportAsync(string tenantId, int limit = 10);
        Task<FinancialSummaryDto> GetFinancialSummaryAsync(string tenantId);
        Task<IEnumerable<OverdueBookReportDto>> GetOverdueBooksReportAsync(string tenantId);
        Task<IEnumerable<CategoryTrendDto>> GetCategoryTrendsReportAsync(string tenantId);
        Task<LibraryDashboardDto> GetLibraryDashboardAsync(string tenantId);
    }
}