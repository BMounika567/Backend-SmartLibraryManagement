using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
using SmartLibraryManagementSystem_Backend.Services;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class IssueReturnRepository : IIssueReturnRepository
    {
        private readonly ContextClass _context;
        private readonly INotificationService _notificationService;
        private readonly IRealTimeService _realTimeService;
        public IssueReturnRepository(ContextClass context, INotificationService notificationService, IRealTimeService realTimeService)
        {
            _context = context;
            _notificationService = notificationService;
            _realTimeService = realTimeService;
        }
        public async Task<BookIssue> IssueBookAsync(Guid bookCopyId, Guid memberId, DateTime dueDate, Guid tenantId, string? notes = null)
        {
            var bookCopy = await _context.BookCopies
                .Include(bc => bc.Book)
                .FirstOrDefaultAsync(bc => bc.Id == bookCopyId && bc.TenantId == tenantId);
            if (bookCopy == null)
                throw new Exception("Book copy not found");
            if (bookCopy.Status != BookCopyStatus.Available)
                throw new Exception("Book copy is not available for issue");
            var userExists = await _context.Users.AnyAsync(u => u.Id == memberId && u.TenantId == tenantId);
            if (!userExists)
                throw new Exception("User not found");
            var issue = new BookIssue
            {
                BookCopyId = bookCopyId,
                UserId = memberId,
                IssueDate = DateTime.UtcNow,
                DueDate = dueDate,
                IsReturned = false,
                TenantId = tenantId,
                CreatedDate = DateTime.UtcNow
            };
            _context.BookIssues.Add(issue);
            bookCopy.Status = BookCopyStatus.Issued;
            bookCopy.LastIssuedDate = DateTime.UtcNow;
            bookCopy.IssueCount++;
            if (bookCopy.Book != null)
            {
                bookCopy.Book.AvailableCopies--;
                bookCopy.Book.IssueCount++;
            }
            await _context.SaveChangesAsync();
            var user = await _context.Users.FindAsync(memberId);
            if (user != null)
            {
                _ = Task.Run(async () => {
                    await _notificationService.SendDueReminderAsync(
                        user.Email, 
                        user.PhoneNumber, 
                        user.Name, 
                        bookCopy.Book.Title, 
                        dueDate
                    );
                });
                await _realTimeService.NotifyBookIssued(tenantId.ToString(), bookCopy.Book.Id, bookCopy.Book.Title, user.Name);
                await _realTimeService.NotifyBookAvailabilityChanged(tenantId.ToString(), bookCopy.Book.Id, bookCopy.Book.AvailableCopies, bookCopy.Book.TotalCopies);
            }
            return issue;
        }
        public async Task<BookIssue> ReturnBookAsync(Guid bookCopyId, Guid tenantId, string? notes = null)
        {
            var issue = await _context.BookIssues
                .Include(i => i.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .FirstOrDefaultAsync(i => i.BookCopyId == bookCopyId && 
                                         !i.IsReturned && 
                                         i.TenantId == tenantId);
            if (issue == null)
                throw new Exception("No active issue found for this book copy");
            issue.ReturnDate = DateTime.UtcNow;
            issue.IsReturned = true;
            issue.BookCopy.Status = BookCopyStatus.Available;
            issue.BookCopy.LastReturnedDate = DateTime.UtcNow;
            if (issue.BookCopy.Book != null)
            {
                issue.BookCopy.Book.AvailableCopies++;
            }
            await _context.SaveChangesAsync();
            var user = await _context.Users.FindAsync(issue.UserId);
            if (user != null)
            {
                await _realTimeService.NotifyBookReturned(tenantId.ToString(), issue.BookCopy.Book.Id, issue.BookCopy.Book.Title, user.Name);
                await _realTimeService.NotifyBookAvailabilityChanged(tenantId.ToString(), issue.BookCopy.Book.Id, issue.BookCopy.Book.AvailableCopies, issue.BookCopy.Book.TotalCopies);
            }
            return issue;
        }
        public async Task<BookIssue> RenewBookAsync(Guid issueId, DateTime newDueDate, Guid tenantId, string? notes = null)
        {
            var issue = await _context.BookIssues
                .FirstOrDefaultAsync(i => i.Id == issueId && 
                                         !i.IsReturned && 
                                         i.TenantId == tenantId);
            if (issue == null)
                throw new Exception("Issue not found or already returned");
            issue.DueDate = newDueDate;
            await _context.SaveChangesAsync();
            return issue;
        }
        public async Task<IEnumerable<BookIssue>> GetMemberCurrentIssuesAsync(Guid memberId, Guid tenantId)
        {
            return await _context.BookIssues
                .Include(i => i.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(i => i.User)
                .Where(i => i.UserId == memberId && 
                           !i.IsReturned && 
                           i.TenantId == tenantId)
                .OrderBy(i => i.DueDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<BookIssue>> GetOverdueBooksAsync(Guid tenantId)
        {
            return await _context.BookIssues
                .Include(i => i.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(i => i.User)
                .Where(i => !i.IsReturned && 
                           i.DueDate < DateTime.UtcNow && 
                           i.TenantId == tenantId)
                .OrderBy(i => i.DueDate)
                .ToListAsync();
        }
        public async Task<BookIssue?> GetActiveIssueByBarcodeAsync(string barcode, Guid tenantId)
        {
            return await _context.BookIssues
                .Include(i => i.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.BookCopy.Barcode == barcode && 
                                         !i.IsReturned && 
                                         i.TenantId == tenantId);
        }
        public async Task<BookIssue?> GetIssueByIdAsync(Guid issueId, Guid tenantId)
        {
            return await _context.BookIssues
                .Include(i => i.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == issueId && i.TenantId == tenantId);
        }
        public async Task<IEnumerable<BookIssue>> GetBooksDueSoonAsync(Guid tenantId, int daysAhead)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(daysAhead);
            return await _context.BookIssues
                .Include(i => i.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(i => i.User)
                .Where(i => !i.IsReturned && 
                           i.DueDate <= cutoffDate && 
                           i.DueDate >= DateTime.UtcNow && 
                           i.TenantId == tenantId)
                .OrderBy(i => i.DueDate)
                .ToListAsync();
        }
    }
}