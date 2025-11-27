using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class AvailabilityRepository : IAvailabilityRepository
    {
        private readonly ContextClass _context;
        public AvailabilityRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<BookAvailabilityDto?> GetBookAvailabilityAsync(Guid bookId, Guid tenantId)
        {
            var book = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Copies)
                .FirstOrDefaultAsync(b => b.Id == bookId && b.TenantId == tenantId);
            if (book == null) return null;
            var activeIssues = await _context.BookIssues
                .Where(bi => bi.BookCopy.BookId == bookId && bi.ReturnDate == null && bi.TenantId == tenantId)
                .Include(bi => bi.BookCopy)
                .ToListAsync();
            var copies = book.Copies.Select(c => {
                var activeIssue = activeIssues.FirstOrDefault(ai => ai.BookCopyId == c.Id);
                return new BookCopyAvailabilityDto
                {
                    Id = c.Id,
                    Barcode = c.Barcode,
                    Status = c.Status.ToString(),
                    Location = $"{book.Floor} - {book.Section} - {book.ShelfNumber}",
                    LastIssuedDate = c.LastIssuedDate,
                    DueDate = activeIssue?.DueDate
                };
            }).ToList();
            var nextReturnDate = activeIssues.Any() ? activeIssues.Min(ai => (DateTime?)ai.DueDate) : null;
            return new BookAvailabilityDto
            {
                BookId = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                TotalCopies = book.TotalCopies,
                AvailableCopies = book.AvailableCopies,
                IssuedCopies = book.TotalCopies - book.AvailableCopies,
                IsAvailable = book.AvailableCopies > 0,
                Category = book.Category?.Name ?? "Uncategorized",
                EstimatedReturnDate = nextReturnDate,
                Copies = copies
            };
        }
        public async Task<IEnumerable<BookAvailabilityDto>> GetAvailableBooksAsync(Guid tenantId)
        {
            return await _context.Books
                .Where(b => b.TenantId == tenantId && b.AvailableCopies > 0)
                .Include(b => b.Category)
                .Select(b => new BookAvailabilityDto
                {
                    BookId = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    ISBN = b.ISBN,
                    TotalCopies = b.TotalCopies,
                    AvailableCopies = b.AvailableCopies,
                    IssuedCopies = b.TotalCopies - b.AvailableCopies,
                    IsAvailable = true,
                    Category = b.Category != null ? b.Category.Name : "Uncategorized"
                })
                .ToListAsync();
        }
        public async Task<IEnumerable<BookAvailabilityDto>> GetUnavailableBooksAsync(Guid tenantId)
        {
            var books = await _context.Books
                .Where(b => b.TenantId == tenantId && b.AvailableCopies == 0)
                .Include(b => b.Category)
                .ToListAsync();
            var bookIds = books.Select(b => b.Id).ToList();
            var activeIssues = await _context.BookIssues
                .Where(bi => bookIds.Contains(bi.BookCopy.BookId) && bi.ReturnDate == null && bi.TenantId == tenantId)
                .Include(bi => bi.BookCopy)
                .ToListAsync();
            return books.Select(b => new BookAvailabilityDto
            {
                BookId = b.Id,
                Title = b.Title,
                Author = b.Author,
                ISBN = b.ISBN,
                TotalCopies = b.TotalCopies,
                AvailableCopies = 0,
                IssuedCopies = b.TotalCopies,
                IsAvailable = false,
                Category = b.Category?.Name ?? "Uncategorized",
                EstimatedReturnDate = activeIssues
                    .Where(ai => ai.BookCopy.BookId == b.Id)
                    .Min(ai => (DateTime?)ai.DueDate)
            });
        }
        public async Task<AvailabilitySummaryDto> GetAvailabilitySummaryAsync(Guid tenantId)
        {
            var books = await _context.Books
                .Where(b => b.TenantId == tenantId)
                .ToListAsync();
            var totalCopies = books.Sum(b => b.TotalCopies);
            var availableCopies = books.Sum(b => b.AvailableCopies);
            return new AvailabilitySummaryDto
            {
                TotalBooks = books.Count,
                TotalCopies = totalCopies,
                AvailableCopies = availableCopies,
                IssuedCopies = totalCopies - availableCopies,
                BooksWithAvailableCopies = books.Count(b => b.AvailableCopies > 0),
                BooksCompletelyIssued = books.Count(b => b.AvailableCopies == 0),
                AvailabilityPercentage = totalCopies > 0 ? Math.Round((double)availableCopies / totalCopies * 100, 2) : 0
            };
        }
    }
}