using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface IPaymentReceiptService
    {
        Task<string> GenerateReceiptAsync(FinePayment payment, User user, BookIssue bookIssue);
        Task SendReceiptEmailAsync(string email, string userName, string receiptContent, string receiptId);
    }
}