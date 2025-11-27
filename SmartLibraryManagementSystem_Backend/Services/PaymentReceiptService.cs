using SmartLibraryManagementSystem_Backend.Models;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class PaymentReceiptService : IPaymentReceiptService
    {
        private readonly IEmailService _emailService;
        public PaymentReceiptService(IEmailService emailService)
        {
            _emailService = emailService;
        }
        public async Task<string> GenerateReceiptAsync(FinePayment payment, User user, BookIssue bookIssue)
        {
            var receiptId = $"RCP-{DateTime.UtcNow:yyyyMMdd}-{payment.Id.ToString()[..8].ToUpper()}";
            var receiptHtml = $@"
                <div style='max-width: 600px; margin: 0 auto; font-family: Arial, sans-serif;'>
                    <div style='text-align: center; border-bottom: 2px solid #2c3e50; padding-bottom: 20px; margin-bottom: 20px;'>
                        <h2 style='color: #2c3e50; margin: 0;'>PAYMENT RECEIPT</h2>
                        <p style='color: #7f8c8d; margin: 5px 0;'>Smart Library Management System</p>
                    </div>
                    <div style='background: #f8f9fa; padding: 20px; border-radius: 8px; margin-bottom: 20px;'>
                        <h3 style='color: #2c3e50; margin-top: 0;'>Receipt Details</h3>
                        <table style='width: 100%; border-collapse: collapse;'>
                            <tr><td style='padding: 8px 0; font-weight: bold;'>Receipt ID:</td><td>{receiptId}</td></tr>
                            <tr><td style='padding: 8px 0; font-weight: bold;'>Date:</td><td>{payment.PaymentDate:MMM dd, yyyy HH:mm}</td></tr>
                            <tr><td style='padding: 8px 0; font-weight: bold;'>Member:</td><td>{user.Name}</td></tr>
                            <tr><td style='padding: 8px 0; font-weight: bold;'>Email:</td><td>{user.Email}</td></tr>
                        </table>
                    </div>
                    <div style='background: #e8f5e8; padding: 20px; border-radius: 8px; margin-bottom: 20px;'>
                        <h3 style='color: #27ae60; margin-top: 0;'>Payment Information</h3>
                        <table style='width: 100%; border-collapse: collapse;'>
                            <tr><td style='padding: 8px 0; font-weight: bold;'>Amount Paid:</td><td style='font-size: 18px; color: #27ae60; font-weight: bold;'>${payment.Amount:F2}</td></tr>
                            <tr><td style='padding: 8px 0; font-weight: bold;'>Payment Method:</td><td>{payment.PaymentMethod}</td></tr>
                            <tr><td style='padding: 8px 0; font-weight: bold;'>Status:</td><td style='color: #27ae60; font-weight: bold;'>{payment.Status}</td></tr>
                        </table>
                    </div>
                    <div style='background: #fff3cd; padding: 20px; border-radius: 8px; margin-bottom: 20px;'>
                        <h3 style='color: #856404; margin-top: 0;'>Fine Details</h3>
                        <p><strong>Book:</strong> {bookIssue.BookCopy?.Book?.Title ?? "N/A"}</p>
                        <p><strong>Issue Date:</strong> {bookIssue.IssueDate:MMM dd, yyyy}</p>
                        <p><strong>Due Date:</strong> {bookIssue.DueDate:MMM dd, yyyy}</p>
                        <p><strong>Return Date:</strong> {bookIssue.ReturnDate?.ToString("MMM dd, yyyy") ?? "Not returned"}</p>
                    </div>
                    <div style='text-align: center; color: #7f8c8d; font-size: 12px; margin-top: 30px; border-top: 1px solid #dee2e6; padding-top: 20px;'>
                        <p>Thank you for your payment!</p>
                        <p>This is a computer-generated receipt. No signature required.</p>
                        <p>For queries, contact library administration.</p>
                    </div>
                </div>";
            return receiptHtml;
        }
        public async Task SendReceiptEmailAsync(string email, string userName, string receiptContent, string receiptId)
        {
            var subject = $"Payment Receipt - {receiptId}";
            await _emailService.SendEmailAsync(email, subject, receiptContent, userName);
        }
    }
}