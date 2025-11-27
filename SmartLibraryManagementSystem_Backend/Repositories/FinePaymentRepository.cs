using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class FinePaymentRepository : IFinePaymentRepository
    {
        private readonly ContextClass _context;
        public FinePaymentRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<IEnumerable<FinePayment>> GetAllAsync()
        {
            return await _context.FinePayments
                .Include(fp => fp.User)
                .Include(fp => fp.BookIssue)
                    .ThenInclude(bi => bi.BookCopy)
                        .ThenInclude(bc => bc.Book)
                .OrderByDescending(fp => fp.CreatedDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<FinePayment>> GetAllAsync(Guid tenantId)
        {
            return await _context.FinePayments
                .Include(fp => fp.User)
                .Include(fp => fp.BookIssue)
                    .ThenInclude(bi => bi.BookCopy)
                        .ThenInclude(bc => bc.Book)
                .Where(fp => fp.TenantId == tenantId)
                .OrderByDescending(fp => fp.CreatedDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<FinePayment>> GetByUserIdAsync(Guid userId, Guid tenantId)
        {
            return await _context.FinePayments
                .Include(fp => fp.BookIssue)
                    .ThenInclude(bi => bi.BookCopy)
                        .ThenInclude(bc => bc.Book)
                .Where(fp => fp.UserId == userId && fp.TenantId == tenantId)
                .OrderByDescending(fp => fp.CreatedDate)
                .ToListAsync();
        }
        public async Task<FinePayment?> GetByIdAsync(Guid id)
        {
            return await _context.FinePayments
                .Include(fp => fp.User)
                .Include(fp => fp.BookIssue)
                    .ThenInclude(bi => bi.BookCopy)
                        .ThenInclude(bc => bc.Book)
                .FirstOrDefaultAsync(fp => fp.Id == id);
        }
        public async Task<FinePayment?> GetByBookIssueIdAsync(Guid bookIssueId)
        {
            return await _context.FinePayments
                .Include(fp => fp.User)
                .Include(fp => fp.BookIssue)
                .FirstOrDefaultAsync(fp => fp.BookIssueId == bookIssueId);
        }
        public async Task<FinePayment> CreateAsync(FinePayment payment)
        {
            _context.FinePayments.Add(payment);
            await _context.SaveChangesAsync();
            return payment;
        }
        public async Task<FinePayment> UpdateAsync(FinePayment payment)
        {
            _context.FinePayments.Update(payment);
            await _context.SaveChangesAsync();
            return payment;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var payment = await GetByIdAsync(id);
            if (payment == null) return false;
            _context.FinePayments.Remove(payment);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<FinePayment>> GetPendingPaymentsAsync(Guid tenantId)
        {
            return await _context.FinePayments
                .Include(fp => fp.User)
                .Include(fp => fp.BookIssue)
                    .ThenInclude(bi => bi.BookCopy)
                        .ThenInclude(bc => bc.Book)
                .Where(fp => fp.TenantId == tenantId && fp.Status == "Pending")
                .OrderByDescending(fp => fp.CreatedDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<FinePayment>> GetPaidPaymentsAsync(Guid tenantId)
        {
            return await _context.FinePayments
                .Include(fp => fp.User)
                .Include(fp => fp.BookIssue)
                    .ThenInclude(bi => bi.BookCopy)
                        .ThenInclude(bc => bc.Book)
                .Where(fp => fp.TenantId == tenantId && fp.Status == "Paid")
                .OrderByDescending(fp => fp.PaymentDate)
                .ToListAsync();
        }
    }
}