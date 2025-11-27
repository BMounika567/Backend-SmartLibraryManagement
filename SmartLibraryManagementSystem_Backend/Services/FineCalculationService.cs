using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
using SmartLibraryManagementSystem_Backend.DTOs.FinePayment;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class FineCalculationService
    {
        private readonly IBookIssueRepository _bookIssueRepository;
        private readonly IFinePaymentService _finePaymentService;
        public FineCalculationService(IBookIssueRepository bookIssueRepository, IFinePaymentService finePaymentService)
        {
            _bookIssueRepository = bookIssueRepository;
            _finePaymentService = finePaymentService;
        }
        public async Task ProcessOverdueFinesAsync(Guid tenantId)
        {
            var overdueIssues = await _bookIssueRepository.GetOverdueIssuesAsync(tenantId);
            foreach (var issue in overdueIssues)
            {
                var existingFine = await _finePaymentService.GetByBookIssueIdAsync(issue.Id);
                if (existingFine != null) continue;
                var daysOverdue = (DateTime.UtcNow - issue.DueDate).Days;
                if (daysOverdue <= 0) continue;
                var fineAmount = daysOverdue * 1.0m;
                var createFineDto = new CreateFinePaymentDto
                {
                    UserId = issue.UserId,
                    BookIssueId = issue.Id,
                    Amount = fineAmount,
                    PaymentMethod = "Pending"
                };
                await _finePaymentService.CreateAsync(createFineDto, tenantId);
            }
        }
    }
}