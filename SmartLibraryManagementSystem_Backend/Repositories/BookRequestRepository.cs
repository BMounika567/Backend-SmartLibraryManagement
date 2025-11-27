using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class BookRequestRepository : IBookRequestRepository
    {
        private readonly ContextClass _context;
        public BookRequestRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<IEnumerable<BookRequest>> GetAllAsync(Guid tenantId)
        {
            return await _context.BookRequests
                .Include(br => br.Book)
                .Include(br => br.User)
                .Include(br => br.ApprovedByLibrarian)
                .Where(br => br.TenantId == tenantId)
                .OrderByDescending(br => br.RequestDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<BookRequest>> GetByUserIdAsync(Guid userId, Guid tenantId)
        {
            return await _context.BookRequests
                .Include(br => br.Book)
                .Where(br => br.UserId == userId && br.TenantId == tenantId)
                .OrderByDescending(br => br.RequestDate)
                .ToListAsync();
        }
        public async Task<BookRequest?> GetByIdAsync(Guid id)
        {
            return await _context.BookRequests
                .Include(br => br.Book)
                .Include(br => br.User)
                .Include(br => br.ApprovedByLibrarian)
                .FirstOrDefaultAsync(br => br.Id == id);
        }
        public async Task<BookRequest> CreateAsync(BookRequest bookRequest)
        {
            _context.BookRequests.Add(bookRequest);
            await _context.SaveChangesAsync();
            return bookRequest;
        }
        public async Task<BookRequest> UpdateAsync(BookRequest bookRequest)
        {
            _context.BookRequests.Update(bookRequest);
            await _context.SaveChangesAsync();
            return bookRequest;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var bookRequest = await _context.BookRequests.FindAsync(id);
            if (bookRequest == null) return false;
            _context.BookRequests.Remove(bookRequest);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<BookRequest>> GetPendingRequestsAsync(Guid tenantId)
        {
            return await _context.BookRequests
                .Include(br => br.Book)
                .Include(br => br.User)
                .Where(br => br.TenantId == tenantId && br.Status == BookRequestStatus.Pending)
                .OrderBy(br => br.RequestDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<BookRequest>> GetExpiredRequestsAsync(Guid tenantId)
        {
            var now = DateTime.UtcNow;
            return await _context.BookRequests
                .Where(br => br.TenantId == tenantId && 
                           br.Status == BookRequestStatus.PendingPickup && 
                           br.PickupDeadline < now)
                .ToListAsync();
        }
        public async Task<bool> HasActiveRequestAsync(Guid userId, Guid bookId, Guid tenantId)
        {
            return await _context.BookRequests
                .AnyAsync(br => br.UserId == userId && 
                              br.BookId == bookId && 
                              br.TenantId == tenantId &&
                              (br.Status == BookRequestStatus.Pending || 
                               br.Status == BookRequestStatus.Approved || 
                               br.Status == BookRequestStatus.PendingPickup));
        }
        public async Task<BookCopy?> GetAvailableBookCopyAsync(Guid bookId)
        {
            var availableCopy = await _context.BookCopies
                .Where(bc => bc.BookId == bookId && bc.Status == BookCopyStatus.Available)
                .FirstOrDefaultAsync();
            return availableCopy;
        }
        public async Task<BookCopy> CreateBookCopyAsync(Guid bookId, Guid tenantId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
                throw new Exception("Book not found");
            var existingCopies = await _context.BookCopies
                .Where(bc => bc.BookId == bookId)
                .ToListAsync();
            var maxCopyNumber = existingCopies.Any() ? existingCopies.Max(bc => bc.CopyNumber) : 0;
            var newCopy = new BookCopy
            {
                Id = Guid.NewGuid(),
                BookId = bookId,
                CopyNumber = maxCopyNumber + 1,
                Barcode = $"{book.ISBN}-{maxCopyNumber + 1:D3}",
                QRCode = Guid.NewGuid().ToString(),
                Status = BookCopyStatus.Available,
                Condition = "Good",
                TenantId = tenantId,
                CreatedDate = DateTime.UtcNow
            };
            _context.BookCopies.Add(newCopy);
            await _context.SaveChangesAsync();
            book.TotalCopies = await _context.BookCopies.CountAsync(bc => bc.BookId == bookId);
            book.AvailableCopies = await _context.BookCopies.CountAsync(bc => bc.BookId == bookId && bc.Status == BookCopyStatus.Available);
            await _context.SaveChangesAsync();
            return newCopy;
        }
    }
}