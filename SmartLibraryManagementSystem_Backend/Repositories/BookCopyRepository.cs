using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class BookCopyRepository : IBookCopyRepository
    {
        private readonly ContextClass _context;
        public BookCopyRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<IEnumerable<BookCopy>> GetAllAsync()
        {
            return await _context.BookCopies
                .Include(bc => bc.Book)
                .Where(bc => bc.IsActive)
                .OrderBy(bc => bc.CopyNumber)
                .ToListAsync();
        }
        public async Task<IEnumerable<BookCopy>> GetAllAsync(Guid tenantId)
        {
            return await _context.BookCopies
                .Include(bc => bc.Book)
                .Where(bc => bc.TenantId == tenantId && bc.IsActive)
                .OrderBy(bc => bc.CopyNumber)
                .ToListAsync();
        }
        public async Task<IEnumerable<BookCopy>> GetByBookIdAsync(Guid bookId, Guid tenantId)
        {
            return await _context.BookCopies
                .Where(bc => bc.BookId == bookId && bc.TenantId == tenantId && bc.IsActive)
                .OrderBy(bc => bc.CopyNumber)
                .ToListAsync();
        }
        public async Task<BookCopy?> GetByIdAsync(Guid id)
        {
            return await _context.BookCopies
                .Include(bc => bc.Book)
                .FirstOrDefaultAsync(bc => bc.Id == id && bc.IsActive);
        }
        public async Task<BookCopy?> GetByBarcodeAsync(string barcode, Guid tenantId)
        {
            return await _context.BookCopies
                .Include(bc => bc.Book)
                .FirstOrDefaultAsync(bc => bc.Barcode == barcode && bc.TenantId == tenantId && bc.IsActive);
        }
        public async Task<BookCopy?> GetByQRCodeAsync(string qrCode, Guid tenantId)
        {
            return await _context.BookCopies
                .Include(bc => bc.Book)
                .FirstOrDefaultAsync(bc => bc.QRCode == qrCode && bc.TenantId == tenantId && bc.IsActive);
        }
        public async Task<BookCopy> CreateAsync(BookCopy bookCopy)
        {
            bookCopy.GenerateCodes();
            _context.BookCopies.Add(bookCopy);
            await _context.SaveChangesAsync();
            return bookCopy;
        }
        public async Task<List<BookCopy>> CreateMultipleAsync(Guid bookId, int numberOfCopies, Guid tenantId)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == bookId);
            if (book == null) throw new Exception("Book not found");
            var lastCopyNumber = await _context.BookCopies
                .Where(bc => bc.BookId == bookId && bc.TenantId == tenantId)
                .MaxAsync(bc => (int?)bc.CopyNumber) ?? 0;
            var bookCopies = new List<BookCopy>();
            for (int i = 1; i <= numberOfCopies; i++)
            {
                var bookCopy = new BookCopy
                {
                    BookId = bookId,
                    CopyNumber = lastCopyNumber + i,
                    TenantId = tenantId,
                    CreatedDate = DateTime.UtcNow,
                    Status = BookCopyStatus.Available,
                    Condition = "Good",
                    IsActive = true
                };
                bookCopy.GenerateCodes();
                bookCopies.Add(bookCopy);
            }
            _context.BookCopies.AddRange(bookCopies);
            book.TotalCopies += numberOfCopies;
            book.AvailableCopies += numberOfCopies;
            await _context.SaveChangesAsync();
            return bookCopies;
        }
        public async Task<BookCopy> UpdateAsync(BookCopy bookCopy)
        {
            _context.BookCopies.Update(bookCopy);
            await _context.SaveChangesAsync();
            return bookCopy;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var bookCopy = await GetByIdAsync(id);
            if (bookCopy == null) return false;
            bookCopy.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}