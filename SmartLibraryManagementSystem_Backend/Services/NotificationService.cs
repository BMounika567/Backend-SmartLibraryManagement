using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly INotificationRepository _notificationRepository;
        public NotificationService(IEmailService emailService, ISmsService smsService, INotificationRepository notificationRepository)
        {
            _emailService = emailService;
            _smsService = smsService;
            _notificationRepository = notificationRepository;
        }
        public async Task SendWelcomeEmailAsync(string email, string userName, string libraryName)
        {
            var subject = "Welcome to Smart Library Management System";
            var message = $@"
                <h3>Welcome {userName}!</h3>
                <p>Your account has been approved for <strong>{libraryName}</strong>.</p>
                <p>You can now:</p>
                <ul>
                    <li>Browse and search books</li>
                    <li>Issue and return books</li>
                    <li>Reserve books</li>
                    <li>Access digital content</li>
                </ul>
                <p>Happy reading!</p>";
            await _emailService.SendEmailAsync(email, subject, message, userName);
        }
        public async Task SendDueReminderAsync(string email, string? phone, string userName, string bookTitle, DateTime dueDate)
        {
            var daysUntilDue = (dueDate - DateTime.UtcNow).Days;
            var subject = "Book Due Reminder";
            var message = $@"
                <h3>Hi {userName},</h3>
                <p>This is a reminder that your book <strong>'{bookTitle}'</strong> is due in {daysUntilDue} day(s).</p>
                <p><strong>Due Date:</strong> {dueDate:MMM dd, yyyy}</p>
                <p>Please return it on time to avoid late fees.</p>";
            await _emailService.SendEmailAsync(email, subject, message, userName);
            if (!string.IsNullOrEmpty(phone) && daysUntilDue <= 1)
            {
                await _smsService.SendSmsAsync(phone, $"Book '{bookTitle}' due {dueDate:MMM dd}. Please return to avoid fees.");
            }
        }
        public async Task SendOverdueNotificationAsync(string email, string? phone, string userName, string bookTitle, int daysPastDue, decimal fineAmount)
        {
            var subject = "Overdue Book - Action Required";
            var message = $@"
                <h3>Hi {userName},</h3>
                <p><strong>OVERDUE NOTICE:</strong> Your book <strong>'{bookTitle}'</strong> is {daysPastDue} day(s) overdue.</p>
                <p><strong>Current Fine:</strong> ${fineAmount:F2}</p>
                <p>Please return the book immediately to avoid additional charges.</p>";
            await _emailService.SendEmailAsync(email, subject, message, userName);
            if (!string.IsNullOrEmpty(phone))
            {
                await _smsService.SendSmsAsync(phone, $"OVERDUE: '{bookTitle}' - {daysPastDue} days. Fine: ${fineAmount:F2}. Return immediately.");
            }
        }
        public async Task SendReservationReadyAsync(string email, string userName, string bookTitle)
        {
            var subject = "Reserved Book Available";
            var message = $@"
                <h3>Hi {userName},</h3>
                <p>Great news! Your reserved book <strong>'{bookTitle}'</strong> is now available for pickup.</p>
                <p>Please visit the library within 3 days to collect your book.</p>";
            await _emailService.SendEmailAsync(email, subject, message, userName);
        }
        public async Task SendReservationAvailableNotificationAsync(Guid userId, Guid bookId, DateTime pickupDeadline)
        {
            try
            {
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task SendAdminApprovalRequestAsync(string adminEmail, string newUserName, string newUserEmail)
        {
            var subject = "New User Registration - Approval Required";
            var message = $@"
                <h3>New User Registration</h3>
                <p>A new user has registered and requires your approval:</p>
                <p><strong>Name:</strong> {newUserName}</p>
                <p><strong>Email:</strong> {newUserEmail}</p>
                <p>Please log in to the admin panel to approve or reject this request.</p>";
            await _emailService.SendEmailAsync(adminEmail, subject, message);
        }
        public async Task SendPaymentConfirmationAsync(string email, string? phone, string userName, decimal amount, string paymentMethod, string receiptId)
        {
            var subject = "Payment Confirmation - Receipt";
            var message = $@"
                <h3>Payment Received</h3>
                <p>Hi {userName},</p>
                <p>We have successfully received your payment.</p>
                <div style='background: #e8f5e8; padding: 15px; border-radius: 5px; margin: 15px 0;'>
                    <p><strong>Amount Paid:</strong> ${amount:F2}</p>
                    <p><strong>Payment Method:</strong> {paymentMethod}</p>
                    <p><strong>Receipt ID:</strong> {receiptId}</p>
                    <p><strong>Date:</strong> {DateTime.UtcNow:MMM dd, yyyy HH:mm}</p>
                </div>
                <p>Thank you for your payment!</p>";
            await _emailService.SendEmailAsync(email, subject, message, userName);
            if (!string.IsNullOrEmpty(phone))
            {
                await _smsService.SendSmsAsync(phone, $"Payment confirmed: ${amount:F2} via {paymentMethod}. Receipt: {receiptId}");
            }
        }
        public async Task SendFinePaymentReminderAsync(string email, string? phone, string userName, decimal totalFines, int overdueBooks)
        {
            var subject = "Outstanding Fines - Payment Required";
            var message = $@"
                <h3>Payment Reminder</h3>
                <p>Hi {userName},</p>
                <p>You have outstanding fines that require payment:</p>
                <div style='background: #fff3cd; padding: 15px; border-radius: 5px; margin: 15px 0;'>
                    <p><strong>Total Outstanding Fines:</strong> ${totalFines:F2}</p>
                    <p><strong>Overdue Books:</strong> {overdueBooks}</p>
                </div>
                <p>Please pay your fines to continue using library services.</p>";
            await _emailService.SendEmailAsync(email, subject, message, userName);
            if (!string.IsNullOrEmpty(phone))
            {
                await _smsService.SendSmsAsync(phone, $"Outstanding fines: ${totalFines:F2} for {overdueBooks} books. Please pay to continue library access.");
            }
        }
        public async Task SendMembershipFeeReminderAsync(string email, string? phone, string userName, decimal feeAmount, DateTime dueDate)
        {
            var daysUntilDue = (dueDate - DateTime.UtcNow).Days;
            var subject = "Membership Fee Due";
            var message = $@"
                <h3>Membership Renewal Required</h3>
                <p>Hi {userName},</p>
                <p>Your library membership fee is due for renewal:</p>
                <div style='background: #d1ecf1; padding: 15px; border-radius: 5px; margin: 15px 0;'>
                    <p><strong>Fee Amount:</strong> ${feeAmount:F2}</p>
                    <p><strong>Due Date:</strong> {dueDate:MMM dd, yyyy}</p>
                    <p><strong>Days Remaining:</strong> {daysUntilDue}</p>
                </div>
                <p>Please renew your membership to continue accessing library services.</p>";
            await _emailService.SendEmailAsync(email, subject, message, userName);
            if (!string.IsNullOrEmpty(phone) && daysUntilDue <= 3)
            {
                await _smsService.SendSmsAsync(phone, $"Membership fee ${feeAmount:F2} due {dueDate:MMM dd}. Renew to continue library access.");
            }
        }
    }
}