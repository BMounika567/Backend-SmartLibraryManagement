namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string toEmail, string subject, string message, string? toName = null);
        Task<bool> SendPasswordResetEmailAsync(string toEmail, string toName, string resetToken);
    }
}