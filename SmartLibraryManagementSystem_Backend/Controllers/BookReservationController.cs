using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookReservationController : BaseController
    {
        private readonly ContextClass _context;
        private readonly IEmailService _emailService;
        public BookReservationController(ContextClass context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllReservations()
        {
            try
            {
                var tenantId = await GetTenantIdAsync(_context);
                var reservations = await _context.BookReservations
                    .Where(r => r.TenantId == tenantId)
                    .Include(r => r.Book)
                    .Include(r => r.User)
                    .Select(r => new {
                        r.Id,
                        r.BookId,
                        BookTitle = r.Book.Title,
                        BookAuthor = r.Book.Author,
                        BookISBN = r.Book.ISBN,
                        r.UserId,
                        UserName = r.User.Name,
                        UserEmail = r.User.Email,
                        r.ReservedDate,
                        r.Status,
                        r.Priority,
                        r.NotifiedDate,
                        r.PickupDeadline,
                        r.CreatedDate
                    })
                    .ToListAsync();
                return Ok(new { success = true, data = reservations });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpGet("my-reservations")]
        public async Task<IActionResult> GetMyReservationsGet()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? 
                                 User.FindFirst("http:
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                {
                    return StatusCode(401, new { success = false, message = "User ID not found in token" });
                }
                var tenantIdClaim = User.FindFirst("TenantId")?.Value;
                if (string.IsNullOrEmpty(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out var tenantId))
                {
                    return StatusCode(401, new { success = false, message = "Tenant ID not found in token" });
                }
                var reservations = await _context.BookReservations
                    .Where(r => r.UserId == userId && r.TenantId == tenantId)
                    .Include(r => r.Book)
                    .Select(r => new {
                        r.Id,
                        r.BookId,
                        BookTitle = r.Book.Title,
                        BookAuthor = r.Book.Author,
                        BookISBN = r.Book.ISBN,
                        r.ReservedDate,
                        r.Status,
                        r.Priority,
                        r.NotifiedDate,
                        r.PickupDeadline
                    })
                    .ToListAsync();
                return Ok(new { success = true, data = reservations });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message, details = ex.InnerException?.Message });
            }
        }
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserReservationsGet(Guid userId)
        {
            try
            {
                var tenantIdClaim = User.FindFirst("TenantId")?.Value;
                if (string.IsNullOrEmpty(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out var tenantId))
                {
                    return StatusCode(401, new { success = false, message = "Tenant ID not found in token" });
                }
                var reservations = await _context.BookReservations
                    .Where(r => r.UserId == userId && r.TenantId == tenantId)
                    .Include(r => r.Book)
                    .Select(r => new {
                        r.Id,
                        r.BookId,
                        BookTitle = r.Book.Title,
                        BookAuthor = r.Book.Author,
                        BookISBN = r.Book.ISBN,
                        r.ReservedDate,
                        r.Status,
                        r.Priority,
                        r.NotifiedDate,
                        r.PickupDeadline
                    })
                    .ToListAsync();
                return Ok(new { success = true, data = reservations });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var tenantId = await GetTenantIdAsync(_context);
                var reservations = await _context.BookReservations
                    .Where(r => r.TenantId == tenantId)
                    .Include(r => r.Book)
                    .Include(r => r.User)
                    .Select(r => new {
                        r.Id,
                        r.BookId,
                        BookTitle = r.Book.Title,
                        BookAuthor = r.Book.Author,
                        BookISBN = r.Book.ISBN,
                        r.UserId,
                        UserName = r.User.Name,
                        UserEmail = r.User.Email,
                        r.ReservedDate,
                        r.Status,
                        r.Priority,
                        r.NotifiedDate,
                        r.PickupDeadline,
                        r.CreatedDate
                    })
                    .ToListAsync();
                return Ok(new { success = true, data = reservations });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-my-reservations")]
        public async Task<IActionResult> GetMyReservations()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? 
                                 User.FindFirst("http:
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                {
                    return StatusCode(401, new { success = false, message = "User ID not found in token" });
                }
                var tenantIdClaim = User.FindFirst("TenantId")?.Value;
                if (string.IsNullOrEmpty(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out var tenantId))
                {
                    return StatusCode(401, new { success = false, message = "Tenant ID not found in token" });
                }
                var reservations = await _context.BookReservations
                    .Where(r => r.UserId == userId && r.TenantId == tenantId)
                    .Include(r => r.Book)
                    .Select(r => new {
                        r.Id,
                        r.BookId,
                        BookTitle = r.Book.Title,
                        BookAuthor = r.Book.Author,
                        BookISBN = r.Book.ISBN,
                        r.ReservedDate,
                        r.Status,
                        r.Priority,
                        r.NotifiedDate,
                        r.PickupDeadline,
                        r.CreatedDate
                    })
                    .ToListAsync();
                return Ok(new { success = true, data = reservations });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message, details = ex.InnerException?.Message });
            }
        }
        [HttpPost("get")]
        public async Task<IActionResult> GetById([FromBody] GetReservationDto dto)
        {
            var reservation = await _context.BookReservations
                .Where(r => r.Id == dto.Id)
                .Include(r => r.Book)
                .Include(r => r.User)
                .Select(r => new {
                    r.Id,
                    r.BookId,
                    BookTitle = r.Book.Title,
                    BookAuthor = r.Book.Author,
                    BookISBN = r.Book.ISBN,
                    r.UserId,
                    UserName = r.User.Name,
                    UserEmail = r.User.Email,
                    r.ReservedDate,
                    r.Status,
                    r.Priority,
                    r.NotifiedDate,
                    r.PickupDeadline
                })
                .FirstOrDefaultAsync();
            if (reservation == null)
                return NotFound();
            return Ok(reservation);
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateReservationRequest request)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? 
                                 User.FindFirst("http:
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                {
                    return StatusCode(401, new { success = false, message = "User ID not found in token" });
                }
                var tenantIdClaim = User.FindFirst("TenantId")?.Value;
                if (string.IsNullOrEmpty(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out var tenantId))
                {
                    return StatusCode(401, new { success = false, message = "Tenant ID not found in token" });
                }
                var reservation = new SmartLibraryManagementSystem_Backend.Models.BookReservation
                {
                    Id = Guid.NewGuid(),
                    BookId = request.BookId,
                    UserId = userId,
                    TenantId = tenantId,
                    ReservedDate = DateTime.UtcNow,
                    Status = "Pending",
                    Priority = 1,
                    CreatedDate = DateTime.UtcNow
                };
                _context.BookReservations.Add(reservation);
                await _context.SaveChangesAsync();
                return Ok(new { 
                    success = true, 
                    message = "Reservation created successfully", 
                    id = reservation.Id,
                    debug = new { userId, tenantId, bookId = request.BookId }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message, details = ex.InnerException?.Message });
            }
        }
        [HttpGet("debug")]
        public async Task<IActionResult> DebugReservations()
        {
            try
            {
                var allReservations = await _context.BookReservations
                    .Select(r => new {
                        r.Id,
                        r.BookId,
                        r.UserId,
                        r.TenantId,
                        r.Status,
                        r.ReservedDate
                    })
                    .ToListAsync();
                return Ok(new { 
                    success = true, 
                    totalCount = allReservations.Count,
                    reservations = allReservations 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        public class CreateReservationRequest
        {
            public Guid BookId { get; set; }
        }
        public class GetReservationDto
        {
            public Guid Id { get; set; }
        }
        public class NotifyAvailableDto
        {
            public Guid Id { get; set; }
        }
        public class ReservationCompletePickupDto
        {
            public Guid Id { get; set; }
        }
        public class CancelReservationDto
        {
            public Guid Id { get; set; }
        }
        public class NotifyBookReturnedDto
        {
            public Guid BookId { get; set; }
        }
        [HttpPost("notify-available")]
        public async Task<IActionResult> NotifyAvailable([FromBody] NotifyAvailableDto dto)
        {
            try
            {
                var reservation = await _context.BookReservations
                    .Include(r => r.User)
                    .Include(r => r.Book)
                    .FirstOrDefaultAsync(r => r.Id == dto.Id);
                if (reservation == null)
                    return NotFound();
                reservation.Status = "Available";
                reservation.NotifiedDate = DateTime.UtcNow;
                reservation.PickupDeadline = DateTime.UtcNow.AddDays(3);
                var emailSubject = "Book Available for Pickup - Smart Library";
                var emailMessage = $@"
                    <h3>Good News! Your Reserved Book is Now Available</h3>
                    <p>Dear {reservation.User.Name},</p>
                    <p>The book you reserved is now available for pickup:</p>
                    <div style='background: #e8f4fd; padding: 15px; border-radius: 5px; margin: 15px 0;'>
                        <strong>Book Title:</strong> {reservation.Book.Title}<br>
                        <strong>Author:</strong> {reservation.Book.Author}<br>
                        <strong>ISBN:</strong> {reservation.Book.ISBN}
                    </div>
                    <p><strong>Pickup Deadline:</strong> {reservation.PickupDeadline:MMM dd, yyyy}</p>
                    <p>Please visit the library within 3 days to collect your book. After the deadline, the reservation will be cancelled.</p>
                    <p>Thank you for using our library services!</p>";
                var emailSent = await _emailService.SendEmailAsync(
                    reservation.User.Email, 
                    emailSubject, 
                    emailMessage, 
                    reservation.User.Name);
                await _context.SaveChangesAsync();
                return Ok(new { 
                    success = true, 
                    message = emailSent ? "User notified successfully via email" : "Reservation updated but email notification failed",
                    emailSent = emailSent
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("complete-pickup")]
        public async Task<IActionResult> CompletePickup([FromBody] ReservationCompletePickupDto dto)
        {
            var reservation = await _context.BookReservations.FindAsync(dto.Id);
            if (reservation == null)
                return NotFound();
            reservation.Status = "Completed";
            reservation.PickupDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Pickup completed successfully" });
        }
        [HttpPost("cancel")]
        public async Task<IActionResult> Cancel([FromBody] CancelReservationDto dto)
        {
            var reservation = await _context.BookReservations.FindAsync(dto.Id);
            if (reservation == null)
                return NotFound();
            reservation.Status = "Cancelled";
            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Reservation cancelled successfully" });
        }
        [HttpPost("get-user-reservations")]
        public async Task<IActionResult> GetUserReservations()
        {
            try
            {
                var userId = GetUserId();
                var tenantIdClaim = User.FindFirst("TenantId")?.Value;
                if (string.IsNullOrEmpty(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out var tenantId))
                {
                    return StatusCode(401, new { success = false, message = "Tenant ID not found in token" });
                }
                var reservations = await _context.BookReservations
                    .Where(r => r.UserId == userId && r.TenantId == tenantId)
                    .Include(r => r.Book)
                    .Select(r => new {
                        r.Id,
                        r.BookId,
                        BookTitle = r.Book.Title,
                        BookAuthor = r.Book.Author,
                        BookISBN = r.Book.ISBN,
                        r.ReservedDate,
                        r.Status,
                        r.Priority,
                        r.NotifiedDate,
                        r.PickupDeadline
                    })
                    .ToListAsync();
                return Ok(new { success = true, data = reservations });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("send-pickup-reminders")]
        public async Task<IActionResult> SendPickupReminders()
        {
            try
            {
                var overdueReservations = await _context.BookReservations
                    .Where(r => r.Status == "Available" && r.PickupDeadline < DateTime.UtcNow)
                    .Include(r => r.User)
                    .Include(r => r.Book)
                    .ToListAsync();
                int remindersSent = 0;
                foreach (var reservation in overdueReservations)
                {
                    var emailSubject = "Urgent: Book Pickup Deadline Passed - Smart Library";
                    var emailMessage = $@"
                        <h3 style='color: #dc3545;'>Urgent: Book Pickup Deadline Has Passed</h3>
                        <p>Dear {reservation.User.Name},</p>
                        <p>Your reserved book pickup deadline has passed. Please collect your book immediately or it will be cancelled:</p>
                        <div style='background: #f8d7da; padding: 15px; border-radius: 5px; margin: 15px 0; border-left: 4px solid #dc3545;'>
                            <strong>Book Title:</strong> {reservation.Book.Title}<br>
                            <strong>Author:</strong> {reservation.Book.Author}<br>
                            <strong>ISBN:</strong> {reservation.Book.ISBN}<br>
                            <strong>Deadline Was:</strong> {reservation.PickupDeadline:MMM dd, yyyy}
                        </div>
                        <p style='color: #dc3545;'><strong>Action Required:</strong> Please visit the library today to collect your book.</p>
                        <p>If not collected soon, your reservation will be automatically cancelled.</p>";
                    var emailSent = await _emailService.SendEmailAsync(
                        reservation.User.Email, 
                        emailSubject, 
                        emailMessage, 
                        reservation.User.Name);
                    if (emailSent) remindersSent++;
                }
                return Ok(new { 
                    success = true, 
                    message = $"Pickup reminders sent: {remindersSent} emails sent for {overdueReservations.Count} overdue reservations",
                    remindersSent = remindersSent,
                    overdueCount = overdueReservations.Count
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("notify-book-returned")]
        public async Task<IActionResult> NotifyBookReturned([FromBody] NotifyBookReturnedDto dto)
        {
            try
            {
                var pendingReservations = await _context.BookReservations
                    .Where(r => r.BookId == dto.BookId && r.Status == "Pending")
                    .Include(r => r.User)
                    .Include(r => r.Book)
                    .OrderBy(r => r.Priority)
                    .ThenBy(r => r.ReservedDate)
                    .ToListAsync();
                if (!pendingReservations.Any())
                {
                    return Ok(new { success = true, message = "No pending reservations for this book" });
                }
                var firstReservation = pendingReservations.First();
                firstReservation.Status = "Available";
                firstReservation.NotifiedDate = DateTime.UtcNow;
                firstReservation.PickupDeadline = DateTime.UtcNow.AddDays(3);
                var emailSubject = "Book Available for Pickup - Smart Library";
                var emailMessage = $@"
                    <h3>Great News! Your Reserved Book is Now Available</h3>
                    <p>Dear {firstReservation.User.Name},</p>
                    <p>The book you reserved has been returned and is now available for pickup:</p>
                    <div style='background: #d4edda; padding: 15px; border-radius: 5px; margin: 15px 0; border-left: 4px solid #28a745;'>
                        <strong>Book Title:</strong> {firstReservation.Book.Title}<br>
                        <strong>Author:</strong> {firstReservation.Book.Author}<br>
                        <strong>ISBN:</strong> {firstReservation.Book.ISBN}
                    </div>
                    <p><strong>Pickup Deadline:</strong> {firstReservation.PickupDeadline:MMM dd, yyyy}</p>
                    <p>You have 3 days to collect your book. Please visit the library during operating hours.</p>
                    <p>Thank you for your patience!</p>";
                var emailSent = await _emailService.SendEmailAsync(
                    firstReservation.User.Email, 
                    emailSubject, 
                    emailMessage, 
                    firstReservation.User.Name);
                await _context.SaveChangesAsync();
                return Ok(new { 
                    success = true, 
                    message = emailSent ? "Next person in queue notified successfully" : "Reservation updated but email notification failed",
                    emailSent = emailSent,
                    notifiedUser = firstReservation.User.Name
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("auto-notify-available")]
        public async Task<IActionResult> AutoNotifyAvailable()
        {
            try
            {
                var pendingReservations = await _context.BookReservations
                    .Where(r => r.Status == "Pending")
                    .Include(r => r.User)
                    .Include(r => r.Book)
                    .ToListAsync();
                int notifiedCount = 0;
                int emailsSent = 0;
                foreach (var reservation in pendingReservations)
                {
                    var availableCopies = await _context.BookCopies
                        .Where(bc => bc.BookId == reservation.BookId && bc.Status == SmartLibraryManagementSystem_Backend.Models.BookCopyStatus.Available)
                        .CountAsync();
                    if (availableCopies > 0)
                    {
                        reservation.Status = "Available";
                        reservation.NotifiedDate = DateTime.UtcNow;
                        reservation.PickupDeadline = DateTime.UtcNow.AddDays(3);
                        notifiedCount++;
                        var emailSubject = "Book Available for Pickup - Smart Library";
                        var emailMessage = $@"
                            <h3>Good News! Your Reserved Book is Now Available</h3>
                            <p>Dear {reservation.User.Name},</p>
                            <p>The book you reserved is now available for pickup:</p>
                            <div style='background: #e8f4fd; padding: 15px; border-radius: 5px; margin: 15px 0;'>
                                <strong>Book Title:</strong> {reservation.Book.Title}<br>
                                <strong>Author:</strong> {reservation.Book.Author}<br>
                                <strong>ISBN:</strong> {reservation.Book.ISBN}
                            </div>
                            <p><strong>Pickup Deadline:</strong> {reservation.PickupDeadline:MMM dd, yyyy}</p>
                            <p>Please visit the library within 3 days to collect your book. After the deadline, the reservation will be cancelled.</p>
                            <p>Thank you for using our library services!</p>";
                        var emailSent = await _emailService.SendEmailAsync(
                            reservation.User.Email, 
                            emailSubject, 
                            emailMessage, 
                            reservation.User.Name);
                        if (emailSent) emailsSent++;
                    }
                }
                await _context.SaveChangesAsync();
                return Ok(new { 
                    success = true, 
                    message = $"Auto-notification processed: {notifiedCount} users notified, {emailsSent} emails sent",
                    notifiedCount = notifiedCount,
                    emailsSent = emailsSent
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}