using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LibrarianDashboardController : BaseController
    {
        private readonly IBookService _bookService;
        private readonly IBookIssueService _bookIssueService;
        private readonly IBookRequestService _bookRequestService;
        private readonly IBookReservationService _bookReservationService;
        private readonly IFinePaymentService _finePaymentService;
        private readonly IUserService _userService;
        public LibrarianDashboardController(
            IBookService bookService,
            IBookIssueService bookIssueService,
            IBookRequestService bookRequestService,
            IBookReservationService bookReservationService,
            IFinePaymentService finePaymentService,
            IUserService userService)
        {
            _bookService = bookService;
            _bookIssueService = bookIssueService;
            _bookRequestService = bookRequestService;
            _bookReservationService = bookReservationService;
            _finePaymentService = finePaymentService;
            _userService = userService;
        }
        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics([FromServices] ContextClass context)
        {
            try
            {
                var tenantId = await GetTenantIdAsync(context);
                var activeReservations = await context.BookReservations
                    .Where(r => r.TenantId == tenantId && r.Status == "Pending")
                    .CountAsync();
                var totalFinesAmount = 0m;
                var overdueBooks = 0;
                var finesCollectedToday = 0m;
                try
                {
                    totalFinesAmount = await context.BookIssues
                        .Where(i => i.TenantId == tenantId && i.FineAmount > 0 && !i.IsReturned)
                        .SumAsync(i => i.FineAmount);
                    finesCollectedToday = await context.FinePayments
                        .Where(p => p.TenantId == tenantId && 
                               p.PaymentDate.HasValue && 
                               p.PaymentDate.Value.Date == DateTime.UtcNow.Date)
                        .SumAsync(p => p.Amount);
                }
                catch { }
                var totalBooks = 0;
                var totalMembers = 0;
                try
                {
                    totalBooks = await context.Books.Where(b => b.TenantId == tenantId).CountAsync();
                }
                catch { }
                try
                {
                    totalMembers = await context.Users.Where(u => u.TenantId == tenantId).CountAsync();
                }
                catch { }
                try
                {
                    overdueBooks = await context.BookIssues
                        .Where(i => i.TenantId == tenantId && i.ReturnDate == null && i.DueDate < DateTime.UtcNow)
                        .CountAsync();
                }
                catch { }
                var result = new
                {
                    TotalBooks = totalBooks,
                    TotalMembers = totalMembers,
                    BooksIssuedToday = 0,
                    BooksReturnedToday = 0,
                    OverdueBooks = overdueBooks,
                    ActiveReservations = activeReservations,
                    PendingRequests = 0,
                    FinesCollected = finesCollectedToday,
                    TotalOutstandingFines = totalFinesAmount
                };
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-statistics")]
        public async Task<IActionResult> GetLibrarianStatistics([FromServices] ContextClass context)
        {
            try
            {
                var tenantId = await GetTenantIdAsync(context);
                var activeReservations = await context.BookReservations
                    .Where(r => r.TenantId == tenantId && r.Status == "Pending")
                    .CountAsync();
                var totalFinesAmount = 0m;
                var overdueBooks = 0;
                var finesCollectedToday = 0m;
                try
                {
                    totalFinesAmount = await context.BookIssues
                        .Where(i => i.TenantId == tenantId && i.FineAmount > 0 && !i.IsReturned)
                        .SumAsync(i => i.FineAmount);
                    finesCollectedToday = await context.FinePayments
                        .Where(p => p.TenantId == tenantId && 
                               p.PaymentDate.HasValue && 
                               p.PaymentDate.Value.Date == DateTime.UtcNow.Date)
                        .SumAsync(p => p.Amount);
                }
                catch { }
                var totalBooks = 0;
                var totalMembers = 0;
                try
                {
                    totalBooks = await context.Books.Where(b => b.TenantId == tenantId).CountAsync();
                }
                catch { }
                try
                {
                    totalMembers = await context.Users.Where(u => u.TenantId == tenantId).CountAsync();
                }
                catch { }
                try
                {
                    overdueBooks = await context.BookIssues
                        .Where(i => i.TenantId == tenantId && i.ReturnDate == null && i.DueDate < DateTime.UtcNow)
                        .CountAsync();
                }
                catch { }
                var result = new
                {
                    TotalBooks = totalBooks,
                    TotalMembers = totalMembers,
                    BooksIssuedToday = 0,
                    BooksReturnedToday = 0,
                    OverdueBooks = overdueBooks,
                    ActiveReservations = activeReservations,
                    PendingRequests = 0,
                    FinesCollected = finesCollectedToday,
                    TotalOutstandingFines = totalFinesAmount
                };
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}