using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CommunicationController : BaseController
    {
        private readonly INotificationService _notificationService;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly IIssueReturnRepository _issueRepository;
        public CommunicationController(INotificationService notificationService, IEmailService emailService, ISmsService smsService, IIssueReturnRepository issueRepository)
        {
            _notificationService = notificationService;
            _emailService = emailService;
            _smsService = smsService;
            _issueRepository = issueRepository;
        }
        [HttpPost("send-email")]
        public async Task<IActionResult> SendEmail([FromBody] SendEmailRequest request)
        {
            try
            {
                var success = await _emailService.SendEmailAsync(request.ToEmail, request.Subject, request.Message, request.ToName);
                return Ok(new { Success = success });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Success = false, Error = ex.Message });
            }
        }
        [HttpPost("send-sms")]
        public async Task<IActionResult> SendSms([FromBody] SendSmsRequest request)
        {
            var success = await _smsService.SendSmsAsync(request.PhoneNumber, request.Message);
            return Ok(new { Success = success });
        }
        [HttpPost("welcome-email")]
        public async Task<IActionResult> SendWelcomeEmail([FromBody] WelcomeEmailRequest request)
        {
            await _notificationService.SendWelcomeEmailAsync(request.Email, request.UserName, request.LibraryName);
            return Ok();
        }
        [HttpPost("due-reminder")]
        public async Task<IActionResult> SendDueReminder([FromBody] DueReminderRequest request)
        {
            await _notificationService.SendDueReminderAsync(request.Email, request.Phone, request.UserName, request.BookTitle, request.DueDate);
            return Ok();
        }
        [HttpPost("overdue-notification")]
        public async Task<IActionResult> SendOverdueNotification([FromBody] OverdueNotificationRequest request)
        {
            await _notificationService.SendOverdueNotificationAsync(request.Email, request.Phone, request.UserName, request.BookTitle, request.DaysPastDue, request.FineAmount);
            return Ok();
        }
        [HttpPost("bulk-overdue-notifications")]
        public async Task<IActionResult> SendBulkOverdueNotifications()
        {
            try
            {
                var tenantId = GetTenantId();
                var overdueBooks = await _issueRepository.GetOverdueBooksAsync(tenantId);
                int notificationsSent = 0;
                foreach (var issue in overdueBooks)
                {
                    var daysPastDue = (DateTime.UtcNow - issue.DueDate).Days;
                    var fineAmount = daysPastDue * 2.0m;
                    await _notificationService.SendOverdueNotificationAsync(
                        issue.User.Email,
                        issue.User.PhoneNumber,
                        issue.User.Name,
                        issue.BookCopy.Book.Title,
                        daysPastDue,
                        fineAmount
                    );
                    notificationsSent++;
                }
                return Ok(new { success = true, notificationsSent, message = $"{notificationsSent} overdue notifications sent" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("bulk-due-reminders")]
        public async Task<IActionResult> SendBulkDueReminders([FromQuery] int daysAhead = 2)
        {
            try
            {
                var tenantId = GetTenantId();
                var upcomingDueBooks = await _issueRepository.GetBooksDueSoonAsync(tenantId, daysAhead);
                int remindersSent = 0;
                foreach (var issue in upcomingDueBooks)
                {
                    await _notificationService.SendDueReminderAsync(
                        issue.User.Email,
                        issue.User.PhoneNumber,
                        issue.User.Name,
                        issue.BookCopy.Book.Title,
                        issue.DueDate
                    );
                    remindersSent++;
                }
                return Ok(new { success = true, remindersSent, message = $"{remindersSent} due reminders sent" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
    public class SendEmailRequest
    {
        public string ToEmail { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? ToName { get; set; }
    }
    public class SendSmsRequest
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
    public class WelcomeEmailRequest
    {
        public string Email { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string LibraryName { get; set; } = string.Empty;
    }
    public class DueReminderRequest
    {
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string BookTitle { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
    }
    public class OverdueNotificationRequest
    {
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string BookTitle { get; set; } = string.Empty;
        public int DaysPastDue { get; set; }
        public decimal FineAmount { get; set; }
    }
}