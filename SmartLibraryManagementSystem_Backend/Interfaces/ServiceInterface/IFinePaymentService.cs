using SmartLibraryManagementSystem_Backend.DTOs.FinePayment;
namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface IFinePaymentService
    {
        Task<IEnumerable<FinePaymentDto>> GetAllAsync();
        Task<IEnumerable<FinePaymentDto>> GetAllAsync(Guid tenantId);
        Task<IEnumerable<FinePaymentDto>> GetByUserIdAsync(Guid userId, Guid tenantId);
        Task<FinePaymentDto> GetByIdAsync(Guid id);
        Task<FinePaymentDto?> GetByBookIssueIdAsync(Guid bookIssueId);
        Task<FinePaymentDto> CreateAsync(CreateFinePaymentDto dto);
        Task<FinePaymentDto> CreateAsync(CreateFinePaymentDto dto, Guid tenantId);
        Task<FinePaymentDto> UpdateAsync(UpdateFinePaymentDto dto);
        Task<FinePaymentDto> ProcessPaymentAsync(ProcessPaymentDto dto);
        Task<FinePaymentDto> PayFineAsync(Guid fineId, PayFineDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<FinePaymentDto>> GetPendingPaymentsAsync(Guid tenantId);
        Task<IEnumerable<FinePaymentDto>> GetPaidPaymentsAsync(Guid tenantId);
    }
}