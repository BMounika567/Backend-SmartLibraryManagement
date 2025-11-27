using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.Data;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SimpleDataController : BaseController
    {
        private readonly ContextClass _context;
        public SimpleDataController(ContextClass context)
        {
            _context = context;
        }
        [HttpGet("book-issues")]
        [Authorize]
        public async Task<IActionResult> GetBookIssues()
        {
            try
            {
                var tenantId = GetTenantId();
                var issues = await _context.BookIssues
                    .Where(i => i.TenantId == tenantId)
                    .Include(i => i.BookCopy)
                        .ThenInclude(bc => bc.Book)
                    .Include(i => i.User)
                    .Select(i => new
                    {
                        i.Id,
                        i.UserId,
                        i.BookCopyId,
                        i.IssueDate,
                        i.DueDate,
                        i.ReturnDate,
                        i.IsReturned,
                        i.FineAmount,
                        UserName = i.User.Name,
                        UserEmail = i.User.Email,
                        BookTitle = i.BookCopy.Book.Title,
                        BookAuthor = i.BookCopy.Book.Author,
                        BookISBN = i.BookCopy.Book.ISBN
                    })
                    .ToListAsync();
                return Ok(new { success = true, data = issues });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("fine-payments")]
        [Authorize]
        public async Task<IActionResult> GetFinePayments()
        {
            try
            {
                var tenantId = GetTenantId();
                var payments = await _context.FinePayments
                    .Where(p => p.TenantId == tenantId)
                    .Include(p => p.User)
                    .Include(p => p.BookIssue)
                        .ThenInclude(bi => bi.BookCopy)
                            .ThenInclude(bc => bc.Book)
                    .Select(p => new
                    {
                        p.Id,
                        p.UserId,
                        p.BookIssueId,
                        p.Amount,
                        p.PaymentMethod,
                        p.PaymentDate,
                        p.Status,
                        p.TransactionId,
                        p.ReceiptId,
                        UserName = p.User.Name,
                        UserEmail = p.User.Email,
                        BookTitle = p.BookIssue.BookCopy.Book.Title
                    })
                    .ToListAsync();
                return Ok(new { success = true, data = payments });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("book-reservations")]
        [Authorize]
        public async Task<IActionResult> GetBookReservations()
        {
            try
            {
                var tenantId = GetTenantId();
                var reservations = await _context.BookReservations
                    .Where(r => r.TenantId == tenantId)
                    .Include(r => r.Book)
                    .Include(r => r.User)
                    .Select(r => new
                    {
                        r.Id,
                        r.BookId,
                        r.UserId,
                        r.ReservedDate,
                        r.Status,
                        r.Priority,
                        r.NotifiedDate,
                        r.PickupDeadline,
                        r.PickupDate,
                        BookTitle = r.Book.Title,
                        BookAuthor = r.Book.Author,
                        BookISBN = r.Book.ISBN,
                        UserName = r.User.Name,
                        UserEmail = r.User.Email
                    })
                    .ToListAsync();
                return Ok(new { success = true, data = reservations });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("library-settings")]
        [Authorize]
        public async Task<IActionResult> GetLibrarySettings()
        {
            try
            {
                var tenantId = GetTenantId();
                var settings = await _context.LibrarySettings
                    .Where(s => s.TenantId == tenantId)
                    .FirstOrDefaultAsync();
                if (settings == null)
                {
                    return Ok(new { success = true, data = (object)null });
                }
                return Ok(new { success = true, data = settings });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("members")]
        [Authorize]
        public async Task<IActionResult> GetMembers()
        {
            try
            {
                var tenantId = GetTenantId();
                var members = await _context.Users
                    .Where(u => u.TenantId == tenantId && u.Role == "Member")
                    .Select(u => new
                    {
                        u.Id,
                        u.Name,
                        u.Email,
                        u.PhoneNumber,
                        u.LibraryMembershipId,
                        u.StudentId,
                        u.IsApprovedByAdmin
                    })
                    .ToListAsync();
                return Ok(new { success = true, data = members });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("dashboard-stats")]
        [Authorize]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                var tenantId = GetTenantId();
                var totalBooks = await _context.Books.CountAsync(b => b.TenantId == tenantId);
                var totalMembers = await _context.Users.CountAsync(u => u.TenantId == tenantId && u.Role == "Member");
                var activeIssues = await _context.BookIssues.CountAsync(i => i.TenantId == tenantId && !i.IsReturned);
                var overdueBooks = await _context.BookIssues.CountAsync(i => i.TenantId == tenantId && !i.IsReturned && i.DueDate < DateTime.Now);
                var totalFines = await _context.FinePayments.Where(f => f.TenantId == tenantId).SumAsync(f => f.Amount);
                var pendingReservations = await _context.BookReservations.CountAsync(r => r.TenantId == tenantId && r.Status == "Pending");
                var stats = new
                {
                    totalBooks,
                    totalMembers,
                    activeIssues,
                    overdueBooks,
                    totalFines,
                    pendingReservations
                };
                return Ok(new { success = true, data = stats });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("data")]
        [Authorize]
        public async Task<IActionResult> GetData()
        {
            try
            {
                var tenantId = GetTenantId();
                var books = await _context.Books
                    .Where(b => b.TenantId == tenantId)
                    .Include(b => b.Category)
                    .Select(b => new { b.Id, b.Title, b.Author, b.ISBN, CategoryName = b.Category.Name, b.PublishYear })
                    .ToListAsync();
                var members = await _context.Users
                    .Where(u => u.TenantId == tenantId && u.Role == "Member")
                    .Select(u => new { u.Id, u.Name, u.Email, u.IsApprovedByAdmin })
                    .ToListAsync();
                var data = new
                {
                    books,
                    members
                };
                return Ok(new { success = true, data });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
