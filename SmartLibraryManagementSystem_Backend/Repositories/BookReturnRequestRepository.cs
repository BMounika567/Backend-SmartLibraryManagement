using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class BookReturnRequestRepository : IBookReturnRequestRepository
    {
        private readonly ContextClass _context;
        public BookReturnRequestRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<IEnumerable<BookReturnRequest>> GetAllAsync(Guid tenantId)
        {
            return await _context.BookReturnRequests
                .Include(brr => brr.BookIssue)
                    .ThenInclude(bi => bi.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(brr => brr.User)
                .Include(brr => brr.ApprovedByLibrarian)
                .Where(brr => brr.TenantId == tenantId)
                .OrderByDescending(brr => brr.RequestDate)
                .ToListAsync();
        }
        public async Task<BookReturnRequest?> GetByIdAsync(Guid id)
        {
            return await _context.BookReturnRequests
                .Include(brr => brr.BookIssue)
                    .ThenInclude(bi => bi.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(brr => brr.User)
                .Include(brr => brr.ApprovedByLibrarian)
                .FirstOrDefaultAsync(brr => brr.Id == id);
        }
        public async Task<IEnumerable<BookReturnRequest>> GetByUserIdAsync(Guid userId, Guid tenantId)
        {
            return await _context.BookReturnRequests
                .Include(brr => brr.BookIssue)
                    .ThenInclude(bi => bi.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Where(brr => brr.UserId == userId && brr.TenantId == tenantId)
                .OrderByDescending(brr => brr.RequestDate)
                .ToListAsync();
        }
        public async Task<BookReturnRequest> CreateAsync(BookReturnRequest request)
        {
            _context.BookReturnRequests.Add(request);
            await _context.SaveChangesAsync();
            return request;
        }
        public async Task<BookReturnRequest> UpdateAsync(BookReturnRequest request)
        {
            _context.BookReturnRequests.Update(request);
            await _context.SaveChangesAsync();
            return request;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var request = await _context.BookReturnRequests.FindAsync(id);
            if (request == null) return false;
            _context.BookReturnRequests.Remove(request);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> HasActiveRequestAsync(Guid bookIssueId, Guid tenantId)
        {
            return await _context.BookReturnRequests
                .AnyAsync(brr => brr.BookIssueId == bookIssueId && 
                               brr.TenantId == tenantId &&
                               brr.Status == BookReturnRequestStatus.Pending);
        }
    }
}