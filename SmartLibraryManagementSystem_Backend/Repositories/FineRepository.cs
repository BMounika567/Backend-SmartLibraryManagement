using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class FineRepository : IFineRepository
    {
        private readonly ContextClass _context;
        public FineRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<BookIssue> CalculateFineAsync(Guid bookIssueId, decimal finePerDay, decimal maxFineAmount, Guid tenantId)
        {
            var issue = await _context.BookIssues
                .Include(i => i.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == bookIssueId && i.TenantId == tenantId);
            if (issue == null)
                throw new Exception("Book issue not found");
            if (issue.DueDate >= DateTime.UtcNow)
                throw new Exception("Book is not overdue");
            var overdueDays = (DateTime.UtcNow - issue.DueDate).Days;
            var calculatedFine = overdueDays * finePerDay;
            var finalFine = Math.Min(calculatedFine, maxFineAmount);
            issue.FineAmount = finalFine;
            await _context.SaveChangesAsync();
            return issue;
        }
        public async Task<FinePayment> PayFineAsync(Guid bookIssueId, decimal paymentAmount, string paymentMethod, Guid tenantId, string? notes = null)
        {
            var issue = await _context.BookIssues
                .FirstOrDefaultAsync(i => i.Id == bookIssueId && i.TenantId == tenantId);
            if (issue == null)
                throw new Exception("Book issue not found");
            if (issue.FineAmount <= 0)
                throw new Exception("No fine amount to pay");
            var remainingFine = issue.FineAmount - _context.FinePayments
                .Where(fp => fp.BookIssueId == bookIssueId)
                .Sum(fp => fp.Amount);
            if (paymentAmount > remainingFine)
                throw new Exception($"Payment amount exceeds remaining fine of ${remainingFine}");
            var payment = new FinePayment
            {
                BookIssueId = bookIssueId,
                UserId = issue.UserId,
                Amount = paymentAmount,
                PaymentMethod = paymentMethod,
                PaymentDate = DateTime.UtcNow,
                Status = "Paid",
                TenantId = tenantId,
                CreatedDate = DateTime.UtcNow
            };
            _context.FinePayments.Add(payment);
            await _context.SaveChangesAsync();
            return payment;
        }
        public async Task<BookIssue> WaiveFineAsync(Guid bookIssueId, string waiverReason, Guid waivedBy, Guid tenantId, string? notes = null)
        {
            var issue = await _context.BookIssues
                .FirstOrDefaultAsync(i => i.Id == bookIssueId && i.TenantId == tenantId);
            if (issue == null)
                throw new Exception("Book issue not found");
            if (issue.FineAmount <= 0)
                throw new Exception("No fine amount to waive");
            var existingPendingPayments = await _context.FinePayments
                .Where(fp => fp.BookIssueId == bookIssueId && fp.Status == "Pending")
                .ToListAsync();
            foreach (var payment in existingPendingPayments)
            {
                payment.Status = "Paid";
                payment.PaymentMethod = "Waived";
                payment.PaymentDate = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync();
            return issue;
        }
        public async Task<IEnumerable<BookIssue>> GetMemberFinesAsync(Guid memberId, Guid tenantId)
        {
            return await _context.BookIssues
                .Include(i => i.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(i => i.User)
                .Include(i => i.FinePayments)
                .Where(i => i.UserId == memberId && 
                           i.FineAmount > 0 && 
                           i.TenantId == tenantId)
                .OrderByDescending(i => i.DueDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<BookIssue>> GetOverdueFinesAsync(Guid tenantId)
        {
            return await _context.BookIssues
                .Include(i => i.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(i => i.User)
                .Include(i => i.FinePayments)
                .Where(i => i.DueDate < DateTime.UtcNow && 
                           !i.IsReturned && 
                           i.TenantId == tenantId)
                .OrderBy(i => i.DueDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<FinePayment>> GetFinePaymentsAsync(Guid bookIssueId, Guid tenantId)
        {
            return await _context.FinePayments
                .Include(fp => fp.BookIssue)
                    .ThenInclude(bi => bi.BookCopy)
                        .ThenInclude(bc => bc.Book)
                .Where(fp => fp.BookIssueId == bookIssueId && fp.TenantId == tenantId)
                .OrderByDescending(fp => fp.PaymentDate)
                .ToListAsync();
        }
        public async Task<decimal> GetMemberTotalFinesAsync(Guid memberId, Guid tenantId)
        {
            var totalFines = await _context.BookIssues
                .Where(i => i.UserId == memberId && i.TenantId == tenantId)
                .SumAsync(i => i.FineAmount);
            var totalPayments = await _context.FinePayments
                .Where(fp => fp.BookIssue.UserId == memberId && fp.TenantId == tenantId)
                .SumAsync(fp => fp.Amount);
            return totalFines - totalPayments;
        }
        public async Task<IEnumerable<BookIssue>> GetAllFinesAsync(Guid tenantId)
        {
            return await _context.BookIssues
                .Include(i => i.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(i => i.User)
                .Include(i => i.FinePayments)
                .Where(i => i.FineAmount > 0 && i.TenantId == tenantId)
                .OrderByDescending(i => i.DueDate)
                .ToListAsync();
        }
        public async Task<BookIssue> AdjustFineAsync(Guid bookIssueId, decimal newAmount, string reason, Guid adjustedBy, Guid tenantId)
        {
            var issue = await _context.BookIssues
                .FirstOrDefaultAsync(i => i.Id == bookIssueId && i.TenantId == tenantId);
            if (issue == null)
                throw new Exception("Book issue not found");
            if (newAmount < 0)
                throw new Exception("Fine amount cannot be negative");
            issue.FineAmount = newAmount;
            await _context.SaveChangesAsync();
            return issue;
        }
        public async Task<decimal> CalculateFineForIssueAsync(Guid issueId, Guid tenantId)
        {
            var issue = await _context.BookIssues
                .FirstOrDefaultAsync(i => i.Id == issueId && i.TenantId == tenantId);
            if (issue == null)
                throw new Exception("Book issue not found");
            if (issue.DueDate >= DateTime.UtcNow)
                return 0;
            var overdueDays = (DateTime.UtcNow - issue.DueDate).Days;
            var finePerDay = 1.0m;
            var maxFine = 50.0m;
            var calculatedFine = overdueDays * finePerDay;
            return Math.Min(calculatedFine, maxFine);
        }
    }
}