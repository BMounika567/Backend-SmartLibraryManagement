using AutoMapper;
using SmartLibraryManagementSystem_Backend.DTOs.FinePayment;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class FinePaymentService : IFinePaymentService
    {
        private readonly IFinePaymentRepository _repo;
        private readonly IMapper _mapper;
        public FinePaymentService(IFinePaymentRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<IEnumerable<FinePaymentDto>> GetAllAsync()
        {
            var payments = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<FinePaymentDto>>(payments);
        }
        public async Task<IEnumerable<FinePaymentDto>> GetAllAsync(Guid tenantId)
        {
            var payments = await _repo.GetAllAsync(tenantId);
            return _mapper.Map<IEnumerable<FinePaymentDto>>(payments);
        }
        public async Task<IEnumerable<FinePaymentDto>> GetByUserIdAsync(Guid userId, Guid tenantId)
        {
            var payments = await _repo.GetByUserIdAsync(userId, tenantId);
            return _mapper.Map<IEnumerable<FinePaymentDto>>(payments);
        }
        public async Task<FinePaymentDto> GetByIdAsync(Guid id)
        {
            var payment = await _repo.GetByIdAsync(id)
                ?? throw new Exception("Fine payment not found");
            return _mapper.Map<FinePaymentDto>(payment);
        }
        public async Task<FinePaymentDto?> GetByBookIssueIdAsync(Guid bookIssueId)
        {
            var payment = await _repo.GetByBookIssueIdAsync(bookIssueId);
            return payment != null ? _mapper.Map<FinePaymentDto>(payment) : null;
        }
        public async Task<FinePaymentDto> CreateAsync(CreateFinePaymentDto dto)
        {
            var payment = _mapper.Map<FinePayment>(dto);
            payment.Status = "Pending";
            var created = await _repo.CreateAsync(payment);
            return _mapper.Map<FinePaymentDto>(created);
        }
        public async Task<FinePaymentDto> CreateAsync(CreateFinePaymentDto dto, Guid tenantId)
        {
            var payment = _mapper.Map<FinePayment>(dto);
            payment.TenantId = tenantId;
            if (dto.PaymentMethod != "Pending")
            {
                payment.Status = "Paid";
                payment.PaymentDate = DateTime.UtcNow;
            }
            else
            {
                payment.Status = "Pending";
            }
            payment.CreatedDate = DateTime.UtcNow;
            var created = await _repo.CreateAsync(payment);
            return _mapper.Map<FinePaymentDto>(created);
        }
        public async Task<FinePaymentDto> UpdateAsync(UpdateFinePaymentDto dto)
        {
            var existing = await _repo.GetByIdAsync(dto.Id)
                ?? throw new Exception("Fine payment not found");
            _mapper.Map(dto, existing);
            if (dto.Status == "Paid" && existing.PaymentDate == null)
            {
                existing.PaymentDate = DateTime.UtcNow;
            }
            var updated = await _repo.UpdateAsync(existing);
            return _mapper.Map<FinePaymentDto>(updated);
        }
        public async Task<FinePaymentDto> ProcessPaymentAsync(ProcessPaymentDto dto)
        {
            var payment = await _repo.GetByIdAsync(dto.PaymentId)
                ?? throw new Exception("Fine payment not found");
            if (payment.Status == "Paid")
                throw new Exception("Payment has already been processed");
            payment.Status = "Paid";
            payment.PaymentMethod = dto.PaymentMethod;
            payment.PaymentDate = dto.PaymentDate ?? DateTime.UtcNow;
            var updated = await _repo.UpdateAsync(payment);
            return _mapper.Map<FinePaymentDto>(updated);
        }
        public async Task<FinePaymentDto> PayFineAsync(Guid fineId, PayFineDto dto)
        {
            var payment = await _repo.GetByIdAsync(fineId)
                ?? throw new Exception("Fine payment not found");
            if (payment.Status == "Paid")
                throw new Exception("Fine has already been paid");
            payment.Status = "Paid";
            payment.PaymentMethod = dto.PaymentMethod;
            payment.PaymentDate = dto.PaymentDate;
            var updated = await _repo.UpdateAsync(payment);
            return _mapper.Map<FinePaymentDto>(updated);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }
        public async Task<IEnumerable<FinePaymentDto>> GetPendingPaymentsAsync(Guid tenantId)
        {
            var pendingPayments = await _repo.GetPendingPaymentsAsync(tenantId);
            return _mapper.Map<IEnumerable<FinePaymentDto>>(pendingPayments);
        }
        public async Task<IEnumerable<FinePaymentDto>> GetPaidPaymentsAsync(Guid tenantId)
        {
            var paidPayments = await _repo.GetPaidPaymentsAsync(tenantId);
            return _mapper.Map<IEnumerable<FinePaymentDto>>(paidPayments);
        }
    }
}