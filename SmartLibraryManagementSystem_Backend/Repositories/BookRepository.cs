using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly ContextClass _context;
        public BookRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books
                .Include(b => b.Category)
                .Where(b => b.IsActive)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }
        public async Task<IEnumerable<Book>> GetAllAsync(Guid tenantId)
        {
            return await _context.Books
                .Include(b => b.Category)
                .Where(b => b.TenantId == tenantId && b.IsActive)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }
        public async Task<Book?> GetByIdAsync(Guid id)
        {
            return await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);
        }
        public async Task<Book?> GetByISBNAsync(string isbn)
        {
            return await _context.Books
                .FirstOrDefaultAsync(b => b.ISBN == isbn);
        }
        public async Task<Book> CreateAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book;
        }
        public async Task<Book> UpdateAsync(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
            return book;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var book = await GetByIdAsync(id);
            if (book == null) return false;
            book.IsActive = false;
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<Book>> GetAllBooksAsync(Guid libraryId)
        {
            return await _context.Books
                .Include(b => b.Category)
                .Where(b => b.TenantId == libraryId && b.IsActive)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }
        public async Task<Book?> GetBookByIdAsync(Guid bookId, Guid libraryId)
        {
            return await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == bookId && b.TenantId == libraryId);
        }
        public async Task<Book> CreateBookAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book;
        }
        public async Task<Book> UpdateBookAsync(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
            return book;
        }
        public async Task DeleteBookAsync(Guid bookId, Guid libraryId)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == bookId && b.TenantId == libraryId);
            if (book != null)
            {
                book.IsActive = false;
                _context.Books.Update(book);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm, Guid libraryId)
        {
            return await _context.Books
                .Include(b => b.Category)
                .Where(b => b.TenantId == libraryId && 
                           (b.Title.Contains(searchTerm) || 
                            b.Author.Contains(searchTerm) || 
                            b.ISBN.Contains(searchTerm)))
                .OrderBy(b => b.Title)
                .ToListAsync();
        }
        public async Task<bool> ISBNExistsAsync(string isbn, Guid libraryId, Guid? excludeBookId = null)
        {
            var query = _context.Books.Where(b => b.ISBN == isbn && b.TenantId == libraryId);
            if (excludeBookId.HasValue)
                query = query.Where(b => b.Id != excludeBookId.Value);
            return await query.AnyAsync();
        }
        public async Task<IEnumerable<BookCategory>> GetAllCategoriesAsync(Guid libraryId)
        {
            return await _context.BookCategories
                .Where(c => c.TenantId == libraryId)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
        public async Task<BookCategory?> GetCategoryByIdAsync(Guid categoryId, Guid libraryId)
        {
            return await _context.BookCategories
                .FirstOrDefaultAsync(c => c.Id == categoryId && c.TenantId == libraryId);
        }
        public async Task<BookCategory> CreateCategoryAsync(BookCategory category)
        {
            _context.BookCategories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }
        public async Task DeleteCategoryAsync(Guid categoryId, Guid libraryId)
        {
            var category = await _context.BookCategories
                .FirstOrDefaultAsync(c => c.Id == categoryId && c.TenantId == libraryId);
            if (category != null)
            {
                _context.BookCategories.Remove(category);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<bool> CategoryNameExistsAsync(string name, Guid libraryId)
        {
            return await _context.BookCategories
                .AnyAsync(c => c.Name == name && c.TenantId == libraryId);
        }
        public async Task<IEnumerable<Book>> AdvancedSearchBooksAsync(BookSearchDto searchDto, Guid libraryId)
        {
            var query = _context.Books
                .Include(b => b.Category)
                .Where(b => b.TenantId == libraryId && b.IsActive);
            if (!string.IsNullOrEmpty(searchDto.SearchTerm))
            {
                query = query.Where(b => b.Title.Contains(searchDto.SearchTerm) ||
                                        b.Author.Contains(searchDto.SearchTerm) ||
                                        b.ISBN.Contains(searchDto.SearchTerm));
            }
            if (searchDto.CategoryId.HasValue)
                query = query.Where(b => b.CategoryId == searchDto.CategoryId.Value);
            if (!string.IsNullOrEmpty(searchDto.Author))
                query = query.Where(b => b.Author.Contains(searchDto.Author));
            if (!string.IsNullOrEmpty(searchDto.Language))
                query = query.Where(b => b.Language == searchDto.Language);
            if (searchDto.PublishYearFrom.HasValue)
                query = query.Where(b => b.PublishYear >= searchDto.PublishYearFrom.Value);
            if (searchDto.PublishYearTo.HasValue)
                query = query.Where(b => b.PublishYear <= searchDto.PublishYearTo.Value);
            if (searchDto.AvailableOnly == true)
                query = query.Where(b => b.AvailableCopies > 0);
            return await query.OrderBy(b => b.Title).ToListAsync();
        }
        public async Task<IEnumerable<Book>> GetPopularBooksAsync(Guid libraryId, int count = 10)
        {
            return await _context.Books
                .Include(b => b.Category)
                .Where(b => b.TenantId == libraryId && b.IsActive)
                .OrderByDescending(b => b.IssueCount)
                .Take(count)
                .ToListAsync();
        }
        public async Task<IEnumerable<Book>> GetRecentlyAddedBooksAsync(Guid libraryId, int count = 10)
        {
            return await _context.Books
                .Include(b => b.Category)
                .Where(b => b.TenantId == libraryId && b.IsActive)
                .OrderByDescending(b => b.CreatedDate)
                .Take(count)
                .ToListAsync();
        }
        public async Task<IEnumerable<BookCopy>> GetBookCopiesAsync(Guid bookId, Guid libraryId)
        {
            if (bookId == Guid.Empty)
                throw new ArgumentException("Book ID cannot be empty", nameof(bookId));
            if (libraryId == Guid.Empty)
                throw new ArgumentException("Library ID cannot be empty", nameof(libraryId));
            return await _context.BookCopies
                .Where(bc => bc.BookId == bookId && bc.TenantId == libraryId && bc.IsActive)
                .OrderBy(bc => bc.CopyNumber)
                .ToListAsync();
        }
        public async Task<BookCopy?> GetBookCopyByIdAsync(Guid copyId, Guid libraryId)
        {
            if (copyId == Guid.Empty)
                throw new ArgumentException("Copy ID cannot be empty", nameof(copyId));
            if (libraryId == Guid.Empty)
                throw new ArgumentException("Library ID cannot be empty", nameof(libraryId));
            return await _context.BookCopies
                .Include(bc => bc.Book)
                .FirstOrDefaultAsync(bc => bc.Id == copyId && bc.TenantId == libraryId && bc.IsActive);
        }
        public async Task<BookCopy?> GetBookCopyByBarcodeAsync(string barcode, Guid libraryId)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                throw new ArgumentNullException(nameof(barcode), "Barcode cannot be null or empty");
            try
            {
                var result = await _context.BookCopies
                    .Where(bc => bc.Barcode == barcode && bc.TenantId == libraryId && bc.IsActive)
                    .FirstOrDefaultAsync();
                if (result != null)
                {
                    await _context.Entry(result)
                        .Reference(bc => bc.Book)
                        .LoadAsync();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<BookCopy?> GetBookCopyByQRCodeAsync(string qrCode, Guid libraryId)
        {
            if (string.IsNullOrWhiteSpace(qrCode))
                throw new ArgumentNullException(nameof(qrCode), "QR code cannot be null or empty");
            return await _context.BookCopies
                .Include(bc => bc.Book)
                .FirstOrDefaultAsync(bc => bc.QRCode == qrCode && bc.TenantId == libraryId && bc.IsActive);
        }
        public async Task<BookCopy> CreateBookCopyAsync(BookCopy bookCopy)
        {
            bookCopy.GenerateCodes();
            _context.BookCopies.Add(bookCopy);
            await _context.SaveChangesAsync();
            return bookCopy;
        }
        public async Task<List<BookCopy>> CreateMultipleBookCopiesAsync(Guid bookId, int numberOfCopies, Guid libraryId)
        {
            var book = await GetBookByIdAsync(bookId, libraryId);
            if (book == null) throw new Exception("Book not found");
            var lastCopyNumber = await _context.BookCopies
                .Where(bc => bc.BookId == bookId && bc.TenantId == libraryId)
                .MaxAsync(bc => (int?)bc.CopyNumber) ?? 0;
            var bookCopies = new List<BookCopy>();
            for (int i = 1; i <= numberOfCopies; i++)
            {
                var bookCopy = new BookCopy
                {
                    BookId = bookId,
                    CopyNumber = lastCopyNumber + i,
                    TenantId = libraryId,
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
        public async Task<BookCopy> UpdateBookCopyAsync(BookCopy bookCopy)
        {
            _context.BookCopies.Update(bookCopy);
            await _context.SaveChangesAsync();
            return bookCopy;
        }
        public async Task DeleteBookCopyAsync(Guid copyId, Guid libraryId)
        {
            var bookCopy = await _context.BookCopies
                .FirstOrDefaultAsync(bc => bc.Id == copyId && bc.TenantId == libraryId);
            if (bookCopy != null)
            {
                bookCopy.IsActive = false;
                await _context.SaveChangesAsync();
            }
        }
    }
}