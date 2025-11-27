using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Hubs;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LibraryAdminDashboardController : BaseController
    {
        private readonly IBookService _bookService;
        private readonly IBookIssueService _bookIssueService;
        private readonly IBookRequestService _bookRequestService;
        private readonly IBookReservationService _bookReservationService;
        private readonly IFinePaymentService _finePaymentService;
        private readonly IUserService _userService;
        private readonly ContextClass _context;
        private readonly IHubContext<LibraryHub> _hubContext;
        public LibraryAdminDashboardController(
            IBookService bookService,
            IBookIssueService bookIssueService,
            IBookRequestService bookRequestService,
            IBookReservationService bookReservationService,
            IFinePaymentService finePaymentService,
            IUserService userService,
            ContextClass context,
            IHubContext<LibraryHub> hubContext)
        {
            _bookService = bookService;
            _bookIssueService = bookIssueService;
            _bookRequestService = bookRequestService;
            _bookReservationService = bookReservationService;
            _finePaymentService = finePaymentService;
            _userService = userService;
            _context = context;
            _hubContext = hubContext;
        }
        [HttpGet("statistics")]
        public async Task<IActionResult> GetAdminStatistics()
        {
            try
            {
                var tenantId = GetTenantId();
                var today = DateTime.UtcNow.Date;
                var books = await _bookService.GetAllAsync(tenantId);
                var totalBooks = books.Count();
                var users = await _userService.GetUsersByLibraryAsync(tenantId);
                var totalUsers = users.Count(u => u.Role == "Member");
                var totalLibrarians = users.Count(u => u.Role == "Librarian");
                var allIssues = await _bookIssueService.GetAllAsync(tenantId);
                var booksIssuedToday = allIssues.Count(i => i.IssueDate.Date == today);
                var booksReturnedToday = allIssues.Count(i => i.ReturnDate?.Date == today);
                var issuedBooks = allIssues.Count(i => i.ReturnDate == null);
                var returnedBooks = allIssues.Count(i => i.ReturnDate != null);
                var overdueBooks = allIssues.Count(i => i.ReturnDate == null && i.DueDate < DateTime.UtcNow);
                var reservations = await _bookReservationService.GetAllAsync(tenantId);
                var activeReservations = reservations.Count(r => r.Status == "Pending");
                var fines = await _finePaymentService.GetAllAsync();
                var finesCollected = fines.Where(f => f.Status == "Paid").Sum(f => f.Amount);
                var finesToday = fines.Where(f => f.Status == "Paid" && f.CreatedDate.Date == today).Sum(f => f.Amount);
                var result = new
                {
                    TotalBooks = totalBooks,
                    TotalUsers = totalUsers,
                    TotalLibrarians = totalLibrarians,
                    IssuedBooks = issuedBooks,
                    ReturnedBooks = returnedBooks,
                    OverdueBooks = overdueBooks,
                    BooksIssuedToday = booksIssuedToday,
                    BooksReturnedToday = booksReturnedToday,
                    ActiveReservations = activeReservations,
                    FinesCollected = finesCollected,
                    FinesToday = finesToday
                };
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("reports/monthly")]
        public async Task<IActionResult> GetMonthlyReport()
        {
            try
            {
                var tenantId = GetTenantId();
                var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
                var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
                var issues = await _bookIssueService.GetAllAsync(tenantId);
                var monthlyIssues = issues.Where(i => i.IssueDate >= startOfMonth && i.IssueDate <= endOfMonth);
                var monthlyReturns = issues.Where(i => i.ReturnDate >= startOfMonth && i.ReturnDate <= endOfMonth);
                var result = new
                {
                    Month = DateTime.UtcNow.ToString("MMMM yyyy"),
                    TotalIssues = monthlyIssues.Count(),
                    TotalReturns = monthlyReturns.Count(),
                    OverdueCount = monthlyIssues.Count(i => i.ReturnDate == null && i.DueDate < DateTime.UtcNow)
                };
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("reports/top-books")]
        public async Task<IActionResult> GetTopBooksReport()
        {
            try
            {
                var tenantId = GetTenantId();
                var issues = await _bookIssueService.GetAllAsync(tenantId);
                var topBooks = issues
                    .GroupBy(i => new { i.BookTitle, i.BookAuthor })
                    .Select(g => new
                    {
                        Title = g.Key.BookTitle,
                        Author = g.Key.BookAuthor,
                        IssueCount = g.Count()
                    })
                    .OrderByDescending(b => b.IssueCount)
                    .Take(10)
                    .ToList();
                return Ok(new { success = true, data = topBooks });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-dashboard-data")]
        public async Task<IActionResult> GetDashboardData([FromBody] GetDashboardDataRequest request = null)
        {
            try
            {
                var tenantId = GetTenantId();
                var currentUserId = GetUserId();
                object actionResult = new { success = true };
                if (request?.Action != null)
                {
                    try
                    {
                        if (request.Action.Type == "approve")
                        {
                            await _userService.ApproveUserAsync(Guid.Parse(request.Action.UserId), currentUserId);
                            actionResult = new { success = true, message = "User approved successfully" };
                        }
                        else if (request.Action.Type == "reject")
                        {
                            await _userService.RejectUserAsync(Guid.Parse(request.Action.UserId), request.Action.Reason, currentUserId);
                            actionResult = new { success = true, message = "User rejected successfully" };
                        }
                    }
                    catch (Exception ex)
                    {
                        actionResult = new { success = false, message = ex.Message };
                    }
                }
                var allUsers = await _userService.GetUsersByLibraryAsync(tenantId);
                var pendingUsers = await _userService.GetPendingApprovalUsersAsync(tenantId);
                var books = await _bookService.GetAllAsync(tenantId);
                var currentUser = await _userService.GetByIdAsync(currentUserId);
                var categories = await _context.BookCategories
                    .Where(c => c.TenantId == tenantId)
                    .Select(c => new { c.Id, c.Name })
                    .ToListAsync();
                var librarians = allUsers.Where(u => u.Role == "Librarian").ToList();
                var finePayments = await _context.FinePayments
                    .Include(fp => fp.User)
                    .Include(fp => fp.BookIssue)
                        .ThenInclude(bi => bi.BookCopy)
                        .ThenInclude(bc => bc.Book)
                    .Where(fp => fp.TenantId == tenantId)
                    .Select(fp => new {
                        fp.Id,
                        fp.BookIssueId,
                        fp.Amount,
                        fp.Status,
                        fp.CreatedDate,
                        fp.PaymentDate,
                        fp.PaymentMethod,
                        UserName = fp.User.Name,
                        BookTitle = fp.BookIssue.BookCopy.Book.Title
                    })
                    .ToListAsync();
                var today = DateTime.UtcNow.Date;
                var allIssues = await _bookIssueService.GetAllAsync(tenantId);
                var reservations = await _context.BookReservations
                    .Where(r => r.TenantId == tenantId)
                    .ToListAsync();
                var statistics = new
                {
                    TotalBooks = books.Count(),
                    TotalUsers = allUsers.Count(u => u.Role == "Member"),
                    TotalLibrarians = librarians.Count(),
                    IssuedBooks = allIssues.Count(i => i.ReturnDate == null),
                    ReturnedBooks = allIssues.Count(i => i.ReturnDate != null),
                    OverdueBooks = allIssues.Count(i => i.ReturnDate == null && i.DueDate < DateTime.UtcNow),
                    BooksIssuedToday = allIssues.Count(i => i.IssueDate.Date == today),
                    BooksReturnedToday = allIssues.Count(i => i.ReturnDate?.Date == today),
                    ActiveReservations = reservations.Count(r => r.Status == "Pending"),
                    FinesCollected = finePayments.Where(f => f.Status == "Paid").Sum(f => f.Amount),
                    FinesToday = finePayments.Where(f => f.Status == "Paid" && f.CreatedDate.Date == today).Sum(f => f.Amount)
                };
                var result = new
                {
                    Users = allUsers,
                    PendingUsers = pendingUsers,
                    Books = books,
                    Categories = categories,
                    Librarians = librarians,
                    FinePayments = finePayments,
                    CurrentUser = currentUser,
                    Statistics = statistics,
                    ActionResult = actionResult
                };
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("approve-user")]
        public async Task<IActionResult> ApproveUser([FromBody] ApproveUserRequest request)
        {
            try
            {
                var approvedBy = GetUserId();
                var user = await _userService.ApproveUserAsync(Guid.Parse(request.UserId), approvedBy);
                return Ok(new { success = true, data = user, message = "User approved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("reject-user")]
        public async Task<IActionResult> RejectUser([FromBody] RejectUserRequest request)
        {
            try
            {
                var rejectedBy = GetUserId();
                var user = await _userService.RejectUserAsync(Guid.Parse(request.UserId), request.Reason, rejectedBy);
                return Ok(new { success = true, data = user, message = "User rejected successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("create-book")]
        public async Task<IActionResult> CreateBook([FromBody] DTOs.Book.CreateBookDto bookData)
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _bookService.CreateAsync(bookData, tenantId);
                return Ok(new { success = true, data = result, message = "Book created successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("update-book")]
        public async Task<IActionResult> UpdateBook([FromBody] DTOs.Book.UpdateBookDto bookData)
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _bookService.UpdateAsync(bookData);
                await _hubContext.Clients.Group($"Library_{tenantId}")
                    .SendAsync("BookUpdated", result);
                return Ok(new { success = true, data = result, message = "Book updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("delete-book")]
        public async Task<IActionResult> DeleteBook([FromBody] DeleteBookRequest request)
        {
            try
            {
                var tenantId = GetTenantId();
                if (!Guid.TryParse(request.Id, out var bookId))
                {
                    return BadRequest(new { success = false, message = "Invalid book ID format" });
                }
                var book = await _context.Books
                    .Where(b => b.Id == bookId && b.TenantId == tenantId)
                    .FirstOrDefaultAsync();
                if (book == null)
                {
                    return NotFound(new { success = false, message = "Book not found" });
                }
                var bookCopies = await _context.BookCopies
                    .Where(bc => bc.BookId == bookId)
                    .ToListAsync();
                var bookCopyIds = bookCopies.Select(bc => bc.Id).ToList();
                var bookIssues = await _context.BookIssues
                    .Where(bi => bookCopyIds.Contains(bi.BookCopyId))
                    .ToListAsync();
                _context.BookIssues.RemoveRange(bookIssues);
                var reviews = await _context.Reviews
                    .Where(r => r.BookId == bookId)
                    .ToListAsync();
                _context.Reviews.RemoveRange(reviews);
                var bookRequests = await _context.BookRequests
                    .Where(br => br.BookId == bookId)
                    .ToListAsync();
                _context.BookRequests.RemoveRange(bookRequests);
                var bookReservations = await _context.BookReservations
                    .Where(br => br.BookId == bookId)
                    .ToListAsync();
                _context.BookReservations.RemoveRange(bookReservations);
                _context.BookCopies.RemoveRange(bookCopies);
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                return Ok(new { success = true, message = "Book deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error deleting book: {ex.Message}" });
            }
        }
        [HttpPost("invite-librarian")]
        public async Task<IActionResult> InviteLibrarian([FromBody] DTOs.LibrarianInvitation.LibrarianInvitationDto inviteData)
        {
            try
            {
                await _context.LibrarianInvitations.AddAsync(new Models.LibrarianInvitation
                {
                    Id = Guid.NewGuid(),
                    Email = inviteData.Email,
                    Name = inviteData.Name,
                    TenantId = GetTenantId(),
                    CreatedBy = GetUserId(),
                    CreatedDate = DateTime.UtcNow,
                    InvitationCode = Guid.NewGuid().ToString()[..10],
                    ExpiresAt = DateTime.UtcNow.AddDays(7),
                    IsUsed = false
                });
                await _context.SaveChangesAsync();
                return Ok(new { success = true, message = "Librarian invitation sent successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("delete-user")]
        public async Task<IActionResult> DeleteUser([FromBody] DeleteUserRequest request)
        {
            try
            {
                var tenantId = GetTenantId();
                if (!Guid.TryParse(request.Id, out var userId))
                {
                    return BadRequest(new { success = false, message = "Invalid user ID format" });
                }
                var user = await _context.Users
                    .Where(u => u.Id == userId && u.TenantId == tenantId)
                    .FirstOrDefaultAsync();
                if (user == null)
                {
                    return NotFound(new { success = false, message = "User not found" });
                }
                var activeIssues = await _context.BookIssues
                    .Where(bi => bi.UserId == userId && bi.ReturnDate == null)
                    .CountAsync();
                if (activeIssues > 0)
                {
                    return BadRequest(new { success = false, message = $"Cannot delete user. User has {activeIssues} active book issue(s). Please return all books first." });
                }
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                return Ok(new { success = true, message = "User deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error deleting user: {ex.Message}" });
            }
        }
    }
    public class ApproveUserRequest
    {
        public string UserId { get; set; }
    }
    public class RejectUserRequest
    {
        public string UserId { get; set; }
        public string Reason { get; set; }
    }
    public class DeleteBookRequest
    {
        public string Id { get; set; }
    }
    public class DeleteUserRequest
    {
        public string Id { get; set; }
    }
    public class GetDashboardDataRequest
    {
        public UserAction Action { get; set; }
    }
    public class UserAction
    {
        public string Type { get; set; }
        public string UserId { get; set; }
        public string Reason { get; set; }
    }
}