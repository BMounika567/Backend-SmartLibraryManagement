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
    public class UserDashboardController : BaseController
    {
        private readonly IBookIssueService _bookIssueService;
        private readonly IBookReservationService _bookReservationService;
        private readonly IBookRequestService _bookRequestService;
        private readonly IFinePaymentService _finePaymentService;
        private readonly INotificationService _notificationService;
        private readonly IBookService _bookService;
        private readonly IBookCategoryService _bookCategoryService;
        private readonly IUserService _userService;
        public UserDashboardController(
            IBookIssueService bookIssueService,
            IBookReservationService bookReservationService,
            IBookRequestService bookRequestService,
            IFinePaymentService finePaymentService,
            INotificationService notificationService,
            IBookService bookService,
            IBookCategoryService bookCategoryService,
            IUserService userService)
        {
            _bookIssueService = bookIssueService;
            _bookReservationService = bookReservationService;
            _bookRequestService = bookRequestService;
            _finePaymentService = finePaymentService;
            _notificationService = notificationService;
            _bookService = bookService;
            _bookCategoryService = bookCategoryService;
            _userService = userService;
        }
        [HttpGet("statistics/{userId}")]
        public async Task<IActionResult> GetUserStatisticsGet(Guid userId, [FromServices] ContextClass context)
        {
            try
            {
                var tenantId = await GetTenantIdAsync(context);
                var activeIssues = await context.BookIssues
                    .Include(i => i.BookCopy)
                    .ThenInclude(bc => bc.Book)
                    .Where(i => i.UserId == userId && i.TenantId == tenantId && i.ReturnDate == null)
                    .ToListAsync();
                var booksIssued = activeIssues.Count;
                var pendingFines = await context.FinePayments
                    .Include(fp => fp.BookIssue)
                        .ThenInclude(bi => bi.BookCopy)
                        .ThenInclude(bc => bc.Book)
                    .Where(fp => fp.UserId == userId && fp.Status == "Pending")
                    .ToListAsync();
                var totalFines = pendingFines.Sum(fp => fp.Amount);
                var overdueBooks = pendingFines.Select(fp => new {
                    bookIssueId = fp.BookIssueId,
                    bookTitle = fp.BookIssue?.BookCopy?.Book?.Title ?? "Unknown",
                    dueDate = fp.BookIssue?.DueDate ?? DateTime.UtcNow,
                    overdueDays = fp.BookIssue != null ? (DateTime.UtcNow - fp.BookIssue.DueDate).Days : 0,
                    fineAmount = fp.Amount
                }).ToList();
                var dueSoon = 0;
                foreach (var issue in activeIssues)
                {
                    var daysUntilDue = (issue.DueDate - DateTime.UtcNow).Days;
                    if (daysUntilDue <= 2 && daysUntilDue >= 0)
                        dueSoon++;
                }
                var recentPayments = await context.FinePayments
                    .Where(p => p.UserId == userId)
                    .OrderByDescending(p => p.CreatedDate)
                    .Take(10)
                    .Select(p => new {
                        id = p.Id,
                        amount = p.Amount,
                        paymentMethod = p.PaymentMethod,
                        paymentDate = p.PaymentDate ?? p.CreatedDate,
                        transactionId = p.TransactionId ?? p.ReceiptId,
                        status = p.Status
                    })
                    .ToListAsync();
                var reservedBooks = await context.BookReservations
                    .Where(r => r.UserId == userId && r.TenantId == tenantId)
                    .CountAsync();
                var result = new
                {
                    BooksIssued = booksIssued,
                    DueSoon = dueSoon,
                    TotalFines = totalFines,
                    ReservedBooks = reservedBooks,
                    OverdueBooks = overdueBooks,
                    RecentPayments = recentPayments,
                    HasOutstandingFines = totalFines > 0,
                    PendingRequests = 0,
                    RecentNotifications = new List<object>()
                };
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-statistics")]
        public async Task<IActionResult> GetUserStatistics([FromServices] ContextClass context)
        {
            try
            {
                var userId = GetUserId();
                var tenantId = await GetTenantIdAsync(context);
                var activeIssues = await context.BookIssues
                    .Include(i => i.BookCopy)
                    .ThenInclude(bc => bc.Book)
                    .Where(i => i.UserId == userId && i.TenantId == tenantId && i.ReturnDate == null)
                    .ToListAsync();
                var booksIssued = activeIssues.Count;
                var totalFines = 0m;
                var overdueBooks = new List<object>();
                var dueSoon = 0;
                foreach (var issue in activeIssues)
                {
                    var daysUntilDue = (issue.DueDate - DateTime.UtcNow).Days;
                    if (daysUntilDue <= 2 && daysUntilDue >= 0)
                        dueSoon++;
                    if (issue.DueDate < DateTime.UtcNow)
                    {
                        var overdueDays = (DateTime.UtcNow - issue.DueDate).Days;
                        var fineAmount = Math.Min(overdueDays * 1.0m, 50.0m);
                        totalFines += fineAmount;
                        overdueBooks.Add(new {
                            bookIssueId = issue.Id,
                            bookTitle = issue.BookCopy?.Book?.Title,
                            dueDate = issue.DueDate,
                            overdueDays = overdueDays,
                            fineAmount = fineAmount
                        });
                    }
                }
                var recentPayments = await context.FinePayments
                    .Where(p => p.UserId == userId)
                    .OrderByDescending(p => p.CreatedDate)
                    .Take(10)
                    .Select(p => new {
                        id = p.Id,
                        amount = p.Amount,
                        paymentMethod = p.PaymentMethod,
                        paymentDate = p.PaymentDate ?? p.CreatedDate,
                        transactionId = p.TransactionId ?? p.ReceiptId,
                        status = p.Status
                    })
                    .ToListAsync();
                var reservedBooks = await context.BookReservations
                    .Where(r => r.UserId == userId && r.TenantId == tenantId)
                    .CountAsync();
                var result = new
                {
                    BooksIssued = booksIssued,
                    DueSoon = dueSoon,
                    TotalFines = totalFines,
                    ReservedBooks = reservedBooks,
                    OverdueBooks = overdueBooks,
                    RecentPayments = recentPayments,
                    HasOutstandingFines = totalFines > 0,
                    PendingRequests = 0,
                    RecentNotifications = new List<object>()
                };
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-dashboard-data")]
        public async Task<IActionResult> GetDashboardData([FromServices] ContextClass context)
        {
            try
            {
                var userId = GetUserId();
                var tenantId = await GetTenantIdAsync(context);
                var borrowedBooksData = await _bookIssueService.GetByUserIdAsync(userId, tenantId);
                var reservations = await _bookReservationService.GetByUserIdAsync(userId, tenantId);
                var paymentsData = await _finePaymentService.GetByUserIdAsync(userId, tenantId);
                var profile = await _userService.GetByIdAsync(userId);
                var books = await _bookService.GetAllAsync(tenantId);
                var categories = await _bookCategoryService.GetAllAsync(tenantId);
                var borrowedBooks = borrowedBooksData.Select(x => new {
                    x.Id,
                    x.BookCopyId,
                    x.BookId,
                    x.BookTitle,
                    x.BookAuthor,
                    x.BookISBN,
                    x.CopyNumber,
                    x.IssueDate,
                    x.DueDate,
                    x.ReturnDate,
                    x.FineAmount,
                    x.IsOverdue,
                    x.DaysOverdue,
                    x.Notes,
                    x.CreatedDate,
                    Status = x.ReturnDate == null ? "Issued" : "Returned"
                });
                var paymentHistory = paymentsData.Select(x => new {
                    x.Id,
                    x.Amount,
                    x.PaymentMethod,
                    x.PaymentDate,
                    x.Status,
                    x.BookTitle,
                    x.BookAuthor,
                    x.CreatedDate
                });
                var pendingFines = await context.FinePayments
                    .Include(fp => fp.BookIssue)
                        .ThenInclude(bi => bi.BookCopy)
                        .ThenInclude(bc => bc.Book)
                    .Where(fp => fp.UserId == userId && fp.Status == "Pending")
                    .ToListAsync();
                var overdueBooks = pendingFines.Select(fp => new {
                    bookIssueId = fp.BookIssueId,
                    bookTitle = fp.BookIssue?.BookCopy?.Book?.Title ?? "Unknown",
                    dueDate = fp.BookIssue?.DueDate ?? DateTime.UtcNow,
                    overdueDays = fp.BookIssue != null ? (DateTime.UtcNow - fp.BookIssue.DueDate).Days : 0,
                    fineAmount = fp.Amount
                }).ToList();
                var recentPayments = await context.FinePayments
                    .Where(p => p.UserId == userId)
                    .OrderByDescending(p => p.CreatedDate)
                    .Take(10)
                    .Select(p => new {
                        id = p.Id,
                        amount = p.Amount,
                        paymentMethod = p.PaymentMethod,
                        paymentDate = p.PaymentDate ?? p.CreatedDate,
                        transactionId = p.TransactionId ?? p.ReceiptId,
                        status = p.Status
                    })
                    .ToListAsync();
                var activeBorrowedBooks = borrowedBooks.Where(b => b.ReturnDate == null);
                var userStats = new {
                    BooksIssued = activeBorrowedBooks.Count(),
                    DueSoon = activeBorrowedBooks.Count(b => (b.DueDate - DateTime.UtcNow).Days <= 2 && (b.DueDate - DateTime.UtcNow).Days >= 0),
                    TotalFines = pendingFines.Sum(fp => fp.Amount),
                    ReservedBooks = reservations.Count(),
                    HasOutstandingFines = pendingFines.Any(),
                    OverdueBooks = overdueBooks,
                    RecentPayments = recentPayments
                };
                var pendingRequestsData = await _bookRequestService.GetByUserIdAsync(userId, tenantId);
                var pendingRequests = pendingRequestsData.Select(pr => new {
                    id = pr.Id,
                    bookTitle = pr.BookTitle,
                    bookAuthor = pr.BookAuthor,
                    requestDate = pr.RequestDate,
                    status = pr.Status
                });
                var result = new {
                    userStats,
                    borrowedBooks,
                    reservations,
                    notifications = new List<object>(),
                    paymentHistory,
                    reviews = new List<object>(),
                    profile,
                    books,
                    categories,
                    pendingRequests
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