using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class BookCategoryRepository : IBookCategoryRepository
    {
        private readonly ContextClass _context;
        public BookCategoryRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<IEnumerable<BookCategory>> GetAllAsync()
        {
            return await _context.BookCategories
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
        public async Task<IEnumerable<BookCategory>> GetAllAsync(Guid tenantId)
        {
            return await _context.BookCategories
                .Where(c => c.TenantId == tenantId)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
        public async Task<BookCategory?> GetByIdAsync(Guid id)
        {
            return await _context.BookCategories
                .FirstOrDefaultAsync(c => c.Id == id);
        }
        public async Task<BookCategory> CreateAsync(BookCategory category)
        {
            _context.BookCategories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }
        public async Task<BookCategory> UpdateAsync(BookCategory category)
        {
            _context.BookCategories.Update(category);
            await _context.SaveChangesAsync();
            return category;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var category = await GetByIdAsync(id);
            if (category == null) return false;
            var hasActiveBooks = await _context.Books
                .AnyAsync(b => b.CategoryId == id && b.IsActive);
            if (hasActiveBooks)
            {
                throw new Exception("Cannot delete category. It contains active books.");
            }
            _context.BookCategories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> NameExistsAsync(string name, Guid tenantId, Guid? excludeId = null)
        {
            var query = _context.BookCategories.Where(c => c.Name == name && c.TenantId == tenantId);
            if (excludeId.HasValue)
                query = query.Where(c => c.Id != excludeId.Value);
            return await query.AnyAsync();
        }
        public async Task<IEnumerable<object>> GetBooksAsync(Guid categoryId, Guid tenantId)
        {
            return await _context.Books
                .Where(b => b.CategoryId == categoryId && b.TenantId == tenantId && b.IsActive)
                .Select(b => new {
                    b.Id,
                    b.Title,
                    b.Author,
                    b.ISBN,
                    b.CategoryId,
                    b.TotalCopies,
                    b.AvailableCopies,
                    b.CoverImageUrl
                })
                .ToListAsync();
        }
    }
}