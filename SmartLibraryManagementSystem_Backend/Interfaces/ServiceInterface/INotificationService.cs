namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface INotificationService
    {
        Task SendWelcomeEmailAsync(string email, string userName, string libraryName);
        Task SendDueReminderAsync(string email, string? phone, string userName, string bookTitle, DateTime dueDate);
        Task SendOverdueNotificationAsync(string email, string? phone, string userName, string bookTitle, int daysPastDue, decimal fineAmount);
        Task SendReservationReadyAsync(string email, string userName, string bookTitle);
        Task SendReservationAvailableNotificationAsync(Guid userId, Guid bookId, DateTime pickupDeadline);
        Task SendAdminApprovalRequestAsync(string adminEmail, string newUserName, string newUserEmail);
        Task SendPaymentConfirmationAsync(string email, string? phone, string userName, decimal amount, string paymentMethod, string receiptId);
        Task SendFinePaymentReminderAsync(string email, string? phone, string userName, decimal totalFines, int overdueBooks);
        Task SendMembershipFeeReminderAsync(string email, string? phone, string userName, decimal feeAmount, DateTime dueDate);
    }
}