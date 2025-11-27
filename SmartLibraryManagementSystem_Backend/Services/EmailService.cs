using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<bool> SendEmailAsync(string toEmail, string subject, string message, string? toName = null)
        {
            try
            {
                var email = new MimeMessage();
                email.From.Add(new MailboxAddress(
                    _configuration["Email:FromName"], 
                    _configuration["Email:FromAddress"]));
                email.To.Add(new MailboxAddress(toName ?? toEmail, toEmail));
                email.Subject = subject;
                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = $@"
                        <html>
                        <body style='font-family: Arial, sans-serif;'>
                            <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                                <h2 style='color: #2c3e50;'>Smart Library Management System</h2>
                                <div style='background: #f8f9fa; padding: 20px; border-radius: 5px;'>
                                    {message}
                                </div>
                                <p style='color: #7f8c8d; font-size: 12px; margin-top: 20px;'>
                                    This is an automated message from Smart Library Management System.
                                </p>
                            </div>
                        </body>
                        </html>",
                    TextBody = message
                };
                email.Body = bodyBuilder.ToMessageBody();
                using var smtp = new SmtpClient();
                smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;
                await smtp.ConnectAsync(
                    _configuration["Email:SmtpHost"], 
                    int.Parse(_configuration["Email:SmtpPort"]), 
                    SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(
                    _configuration["Email:Username"], 
                    _configuration["Email:Password"]);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> SendPasswordResetEmailAsync(string toEmail, string toName, string resetToken)
        {
            var resetLink = $"{_configuration["Frontend:BaseUrl"]}/reset-password?token={resetToken}&email={toEmail}";
            var message = $@"
                <h3>Password Reset Request</h3>
                <p>Hello {toName},</p>
                <p>You have requested to reset your password. Click the link below to reset your password:</p>
                <p><a href='{resetLink}' style='background: #007bff; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px;'>Reset Password</a></p>
                <p>This link will expire in 1 hour.</p>
                <p>If you did not request this password reset, please ignore this email.</p>";
            return await SendEmailAsync(toEmail, "Password Reset Request", message, toName);
        }
    }
}