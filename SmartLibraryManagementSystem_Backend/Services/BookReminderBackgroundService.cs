using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class BookReminderService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<BookReminderService> _logger;
        private static DateTime _lastReminderCheck = DateTime.MinValue;
        public BookReminderService(IServiceProvider serviceProvider, ILogger<BookReminderService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }
        public async Task CheckAndSendRemindersAsync()
        {
            var today = DateTime.UtcNow.Date;
            if (_lastReminderCheck.Date == today)
            {
                _logger.LogInformation("Reminders already sent today, skipping");
                return;
            }
            try
            {
                await SendDailyReminders();
                _lastReminderCheck = today;
                _logger.LogInformation("Daily reminders completed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while sending daily reminders");
            }
        }
        private async Task SendDailyReminders()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ContextClass>();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
            var today = DateTime.UtcNow.Date;
            var reminderDate = today.AddDays(2);
            var overdueDate = today.AddDays(-5);
            _logger.LogInformation("Starting daily reminder service at {Time}", DateTime.UtcNow);
            await SendDueReminders(context, emailService, reminderDate);
            await SendDueTodayReminders(context, emailService, today);
            await SendOverdueReminders(context, emailService, overdueDate, today);
            _logger.LogInformation("Completed daily reminder service at {Time}", DateTime.UtcNow);
        }
        private async Task SendDueReminders(ContextClass context, IEmailService emailService, DateTime reminderDate)
        {
            var dueSoonBooks = await context.BookIssues
                .Include(bi => bi.User)
                .Include(bi => bi.BookCopy)
                .ThenInclude(bc => bc.Book)
                .Where(bi => bi.ReturnDate == null && bi.DueDate.Date == reminderDate)
                .ToListAsync();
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
                await emailService.SendEmailAsync(issue.User.Email, subject, message, issue.User.Name);
                _logger.LogInformation("Sent due reminder to {Email} for book {BookTitle}", issue.User.Email, issue.BookCopy?.Book?.Title);
            }
        }
        private async Task SendDueTodayReminders(ContextClass context, IEmailService emailService, DateTime today)
        {
            var dueTodayBooks = await context.BookIssues
                .Include(bi => bi.User)
                .Include(bi => bi.BookCopy)
                .ThenInclude(bc => bc.Book)
                .Where(bi => bi.ReturnDate == null && bi.DueDate.Date == today)
                .ToListAsync();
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
                await emailService.SendEmailAsync(issue.User.Email, subject, message, issue.User.Name);
                _logger.LogInformation("Sent due today reminder to {Email} for book {BookTitle}", issue.User.Email, issue.BookCopy?.Book?.Title);
            }
        }
        private async Task SendOverdueReminders(ContextClass context, IEmailService emailService, DateTime overdueDate, DateTime today)
        {
            var overdueBooks = await context.BookIssues
                .Include(bi => bi.User)
                .Include(bi => bi.BookCopy)
                .ThenInclude(bc => bc.Book)
                .Where(bi => bi.ReturnDate == null && bi.DueDate.Date == overdueDate)
                .ToListAsync();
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
                        <p><strong>Current Fine:</strong> ₹{fineAmount:F2}</p>
                    </div>
                    <p><strong>Please return the book immediately to avoid additional charges.</strong></p>
                    <p>Fine will be collected when you return the book to the librarian.</p>";
                await emailService.SendEmailAsync(issue.User.Email, subject, message, issue.User.Name);
                _logger.LogInformation("Sent overdue reminder to {Email} for book {BookTitle}, fine: ₹{Fine}", issue.User.Email, issue.BookCopy?.Book?.Title, fineAmount);
            }
        }
    }
}