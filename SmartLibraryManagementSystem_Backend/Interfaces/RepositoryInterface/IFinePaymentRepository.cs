using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface IFinePaymentRepository
    {
        Task<IEnumerable<FinePayment>> GetAllAsync();
        Task<IEnumerable<FinePayment>> GetAllAsync(Guid tenantId);
        Task<IEnumerable<FinePayment>> GetByUserIdAsync(Guid userId, Guid tenantId);
        Task<FinePayment?> GetByIdAsync(Guid id);
        Task<FinePayment?> GetByBookIssueIdAsync(Guid bookIssueId);
        Task<FinePayment> CreateAsync(FinePayment payment);
        Task<FinePayment> UpdateAsync(FinePayment payment);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<FinePayment>> GetPendingPaymentsAsync(Guid tenantId);
        Task<IEnumerable<FinePayment>> GetPaidPaymentsAsync(Guid tenantId);
    }
}