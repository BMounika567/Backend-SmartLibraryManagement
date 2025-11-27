using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface IBookCategoryRepository
    {
        Task<IEnumerable<BookCategory>> GetAllAsync();
        Task<IEnumerable<BookCategory>> GetAllAsync(Guid tenantId);
        Task<BookCategory?> GetByIdAsync(Guid id);
        Task<BookCategory> CreateAsync(BookCategory category);
        Task<BookCategory> UpdateAsync(BookCategory category);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> NameExistsAsync(string name, Guid tenantId, Guid? excludeId = null);
        Task<IEnumerable<object>> GetBooksAsync(Guid categoryId, Guid tenantId);
    }
}