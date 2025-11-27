using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Services;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly IReportRepository _reportRepository;
        private readonly IReportService _reportService;
        private const string TenantId = "2625f0a2-e52f-4294-95a1-3eafb3347372";
        public ReportController(IReportRepository reportRepository, IReportService reportService)
        {
            _reportRepository = reportRepository;
            _reportService = reportService;
        }
        [HttpGet("popular-books")]
        public async Task<IActionResult> GetPopularBooks([FromQuery] int limit = 10)
        {
            var report = await _reportRepository.GetPopularBooksReportAsync(TenantId, limit);
            return Ok(new { success = true, data = report });
        }
        [HttpGet("popular-books/download")]
        public async Task<IActionResult> DownloadPopularBooksReport([FromQuery] int limit = 10)
        {
            var report = await _reportRepository.GetPopularBooksReportAsync(TenantId, limit);
            var excelFile = _reportService.GeneratePopularBooksExcel(report);
            return File(excelFile, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                       $"Popular_Books_Report_{DateTime.Now:yyyyMMdd}.xlsx");
        }
        [HttpGet("active-users")]
        public async Task<IActionResult> GetActiveUsers([FromQuery] int limit = 10)
        {
            var report = await _reportRepository.GetActiveUsersReportAsync(TenantId, limit);
            return Ok(new { success = true, data = report });
        }
        [HttpGet("active-users/download")]
        public async Task<IActionResult> DownloadActiveUsersReport([FromQuery] int limit = 10)
        {
            var report = await _reportRepository.GetActiveUsersReportAsync(TenantId, limit);
            var excelFile = _reportService.GenerateActiveUsersExcel(report);
            return File(excelFile, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                       $"Active_Users_Report_{DateTime.Now:yyyyMMdd}.xlsx");
        }
        [HttpGet("financial-summary")]
        public async Task<IActionResult> GetFinancialSummary()
        {
            var report = await _reportRepository.GetFinancialSummaryAsync(TenantId);
            return Ok(new { success = true, data = report });
        }
        [HttpGet("financial-summary/download")]
        public async Task<IActionResult> DownloadFinancialSummary()
        {
            var report = await _reportRepository.GetFinancialSummaryAsync(TenantId);
            var excelFile = _reportService.GenerateFinancialSummaryExcel(report);
            return File(excelFile, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                       $"Financial_Summary_{DateTime.Now:yyyyMMdd}.xlsx");
        }
        [HttpGet("overdue-books")]
        public async Task<IActionResult> GetOverdueBooks()
        {
            var report = await _reportRepository.GetOverdueBooksReportAsync(TenantId);
            return Ok(new { success = true, data = report });
        }
        [HttpGet("overdue-books/download")]
        public async Task<IActionResult> DownloadOverdueBooksReport()
        {
            var report = await _reportRepository.GetOverdueBooksReportAsync(TenantId);
            var excelFile = _reportService.GenerateOverdueBooksExcel(report);
            return File(excelFile, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                       $"Overdue_Books_Report_{DateTime.Now:yyyyMMdd}.xlsx");
        }
        [HttpGet("category-trends")]
        public async Task<IActionResult> GetCategoryTrends()
        {
            var report = await _reportRepository.GetCategoryTrendsReportAsync(TenantId);
            return Ok(new { success = true, data = report });
        }
        [HttpGet("library-dashboard")]
        public async Task<IActionResult> GetLibraryDashboard()
        {
            var dashboard = await _reportRepository.GetLibraryDashboardAsync(TenantId);
            return Ok(new { success = true, data = dashboard });
        }
    }
}