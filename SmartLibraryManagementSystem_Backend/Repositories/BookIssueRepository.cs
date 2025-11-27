using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class BookIssueRepository : IBookIssueRepository
    {
        private readonly ContextClass _context;
        public BookIssueRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<IEnumerable<BookIssue>> GetAllAsync()
        {
            return await _context.BookIssues
                .Include(bi => bi.User)
                .Include(bi => bi.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .OrderByDescending(bi => bi.IssueDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<BookIssue>> GetAllAsync(Guid tenantId)
        {
            return await _context.BookIssues
                .Include(bi => bi.User)
                .Include(bi => bi.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Where(bi => bi.TenantId == tenantId)
                .OrderByDescending(bi => bi.IssueDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<BookIssue>> GetByUserIdAsync(Guid userId, Guid tenantId)
        {
            return await _context.BookIssues
                .Include(bi => bi.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Where(bi => bi.UserId == userId && bi.TenantId == tenantId)
                .OrderByDescending(bi => bi.IssueDate)
                .ToListAsync();
        }
        public async Task<BookIssue?> GetByIdAsync(Guid id)
        {
            return await _context.BookIssues
                .Include(bi => bi.User)
                .Include(bi => bi.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .FirstOrDefaultAsync(bi => bi.Id == id);
        }
        public async Task<BookIssue?> GetActiveIssueByBookCopyIdAsync(Guid bookCopyId)
        {
            return await _context.BookIssues
                .Include(bi => bi.User)
                .Include(bi => bi.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .FirstOrDefaultAsync(bi => bi.BookCopyId == bookCopyId && !bi.IsReturned);
        }
        public async Task<BookIssue> CreateAsync(BookIssue bookIssue)
        {
            _context.BookIssues.Add(bookIssue);
            await _context.SaveChangesAsync();
            return bookIssue;
        }
        public async Task<BookIssue> UpdateAsync(BookIssue bookIssue)
        {
            _context.BookIssues.Update(bookIssue);
            await _context.SaveChangesAsync();
            return bookIssue;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var bookIssue = await GetByIdAsync(id);
            if (bookIssue == null) return false;
            _context.BookIssues.Remove(bookIssue);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<BookIssue>> GetOverdueIssuesAsync(Guid tenantId)
        {
            return await _context.BookIssues
                .Include(bi => bi.User)
                .Include(bi => bi.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Where(bi => bi.TenantId == tenantId && 
                           !bi.IsReturned && 
                           bi.DueDate < DateTime.UtcNow)
                .OrderBy(bi => bi.DueDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<BookIssue>> GetActiveIssuesAsync(Guid tenantId)
        {
            return await _context.BookIssues
                .Include(bi => bi.User)
                .Include(bi => bi.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Where(bi => bi.TenantId == tenantId && !bi.IsReturned)
                .OrderByDescending(bi => bi.IssueDate)
                .ToListAsync();
        }
    }
}