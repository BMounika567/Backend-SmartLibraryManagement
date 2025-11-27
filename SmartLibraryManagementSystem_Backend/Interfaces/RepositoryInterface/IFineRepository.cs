using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface IFineRepository
    {
        Task<BookIssue> CalculateFineAsync(Guid bookIssueId, decimal finePerDay, decimal maxFineAmount, Guid tenantId);
        Task<FinePayment> PayFineAsync(Guid bookIssueId, decimal paymentAmount, string paymentMethod, Guid tenantId, string? notes = null);
        Task<BookIssue> WaiveFineAsync(Guid bookIssueId, string waiverReason, Guid waivedBy, Guid tenantId, string? notes = null);
        Task<IEnumerable<BookIssue>> GetMemberFinesAsync(Guid memberId, Guid tenantId);
        Task<IEnumerable<BookIssue>> GetOverdueFinesAsync(Guid tenantId);
        Task<IEnumerable<FinePayment>> GetFinePaymentsAsync(Guid bookIssueId, Guid tenantId);
        Task<decimal> GetMemberTotalFinesAsync(Guid memberId, Guid tenantId);
        Task<IEnumerable<BookIssue>> GetAllFinesAsync(Guid tenantId);
        Task<BookIssue> AdjustFineAsync(Guid bookIssueId, decimal newAmount, string reason, Guid adjustedBy, Guid tenantId);
        Task<decimal> CalculateFineForIssueAsync(Guid issueId, Guid tenantId);
    }
}