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
    public class BookReminderController : BaseController
    {
        private readonly IEmailService _emailService;
        public BookReminderController(IEmailService emailService)
        {
            _emailService = emailService;
        }
        [HttpPost("send-due-reminders")]
        public async Task<IActionResult> SendDueReminders([FromServices] ContextClass context)
        {
            try
            {
                var tenantId = await GetTenantIdAsync(context);
                var today = DateTime.UtcNow.Date;
                var reminderDate = today.AddDays(2);
                var dueSoonBooks = await context.BookIssues
                    .Include(bi => bi.User)
                    .Include(bi => bi.BookCopy)
                    .ThenInclude(bc => bc.Book)
                    .Where(bi => bi.TenantId == tenantId && 
                                bi.ReturnDate == null && 
                                bi.DueDate.Date == reminderDate)
                    .ToListAsync();
                var emailsSent = 0;
                foreach (var issue in dueSoonBooks)
                {
                    var subject = "Book Return Reminder - Due in 2 Days";
                    var message = $@"
                        <h3>Hi {issue.User.Name},</h3>
                        <p>This is a friendly reminder that your book is due for return in 2 days.</p>
                        <div style='background: #fff3cd; padding: 15px; border-radius: 5px; margin: 15px 0;'>
                            <p><strong>Book:</strong> {issue.BookCopy?.Book?.Title}</p>
                            <p><strong>Due Date:</strong> {issue.DueDate:MMM dd, yyyy}</p>
                            <p><strong>Days Remaining:</strong> 2 days</p>
                        </div>
                        <p>Please return the book on time to avoid late fees.</p>";
                    var sent = await _emailService.SendEmailAsync(issue.User.Email, subject, message, issue.User.Name);
                    if (sent) emailsSent++;
                }
                return Ok(new { success = true, emailsSent, message = $"Sent {emailsSent} due reminders" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("send-due-today-reminders")]
        public async Task<IActionResult> SendDueTodayReminders([FromServices] ContextClass context)
        {
            try
            {
                var tenantId = await GetTenantIdAsync(context);
                var today = DateTime.UtcNow.Date;
                var dueTodayBooks = await context.BookIssues
                    .Include(bi => bi.User)
                    .Include(bi => bi.BookCopy)
                    .ThenInclude(bc => bc.Book)
                    .Where(bi => bi.TenantId == tenantId && 
                                bi.ReturnDate == null && 
                                bi.DueDate.Date == today)
                    .ToListAsync();
                var emailsSent = 0;
                foreach (var issue in dueTodayBooks)
                {
                    var subject = "Book Return Due Today";
                    var message = $@"
                        <h3>Hi {issue.User.Name},</h3>
                        <p><strong>Important:</strong> Your book is due for return TODAY.</p>
                        <div style='background: #f8d7da; padding: 15px; border-radius: 5px; margin: 15px 0;'>
                            <p><strong>Book:</strong> {issue.BookCopy?.Book?.Title}</p>
                            <p><strong>Due Date:</strong> {issue.DueDate:MMM dd, yyyy} (TODAY)</p>
                        </div>
                        <p>Please return the book today to avoid late fees starting tomorrow.</p>";
                    var sent = await _emailService.SendEmailAsync(issue.User.Email, subject, message, issue.User.Name);
                    if (sent) emailsSent++;
                }
                return Ok(new { success = true, emailsSent, message = $"Sent {emailsSent} due today reminders" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("send-overdue-reminders")]
        public async Task<IActionResult> SendOverdueReminders([FromServices] ContextClass context)
        {
            try
            {
                var tenantId = await GetTenantIdAsync(context);
                var today = DateTime.UtcNow.Date;
                var overdueDate = today.AddDays(-5);
                var overdueBooks = await context.BookIssues
                    .Include(bi => bi.User)
                    .Include(bi => bi.BookCopy)
                    .ThenInclude(bc => bc.Book)
                    .Where(bi => bi.TenantId == tenantId && 
                                bi.ReturnDate == null && 
                                bi.DueDate.Date == overdueDate)
                    .ToListAsync();
                var emailsSent = 0;
                foreach (var issue in overdueBooks)
                {
                    var overdueDays = (today - issue.DueDate.Date).Days;
                    var fineAmount = Math.Min(overdueDays * 1.0m, 50.0m);
                    var subject = "Overdue Book - Immediate Action Required";
                    var message = $@"
                        <h3>Hi {issue.User.Name},</h3>
                        <p><strong>URGENT:</strong> Your book is now {overdueDays} days overdue.</p>
                        <div style='background: #f8d7da; padding: 15px; border-radius: 5px; margin: 15px 0;'>
                            <p><strong>Book:</strong> {issue.BookCopy?.Book?.Title}</p>
                            <p><strong>Due Date:</strong> {issue.DueDate:MMM dd, yyyy}</p>
                            <p><strong>Days Overdue:</strong> {overdueDays} days</p>
                            <p><strong>Current Fine:</strong> ${fineAmount:F2}</p>
                        </div>
                        <p><strong>Please return the book immediately to avoid additional charges.</strong></p>
                        <p>Fine will be collected when you return the book to the librarian.</p>";
                    var sent = await _emailService.SendEmailAsync(issue.User.Email, subject, message, issue.User.Name);
                    if (sent) emailsSent++;
                }
                return Ok(new { success = true, emailsSent, message = $"Sent {emailsSent} overdue reminders" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("send-all-reminders")]
        public async Task<IActionResult> SendAllReminders([FromServices] ContextClass context)
        {
            try
            {
                var dueReminders = await SendDueReminders(context);
                var dueTodayReminders = await SendDueTodayReminders(context);
                var overdueReminders = await SendOverdueReminders(context);
                var totalSent = 0;
                if (dueReminders is OkObjectResult dueResult) totalSent += (int)((dynamic)dueResult.Value).emailsSent;
                if (dueTodayReminders is OkObjectResult todayResult) totalSent += (int)((dynamic)todayResult.Value).emailsSent;
                if (overdueReminders is OkObjectResult overdueResult) totalSent += (int)((dynamic)overdueResult.Value).emailsSent;
                return Ok(new { success = true, totalEmailsSent = totalSent, message = $"Sent {totalSent} total reminder emails" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}