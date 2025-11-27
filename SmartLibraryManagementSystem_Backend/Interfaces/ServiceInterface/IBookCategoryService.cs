using SmartLibraryManagementSystem_Backend.DTOs.BookCategory;
namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface IBookCategoryService
    {
        Task<IEnumerable<BookCategoryDto>> GetAllAsync();
        Task<IEnumerable<BookCategoryDto>> GetAllAsync(Guid tenantId);
        Task<BookCategoryDto> GetByIdAsync(Guid id);
        Task<BookCategoryDto> CreateAsync(CreateBookCategoryDto dto);
        Task<BookCategoryDto> CreateAsync(CreateBookCategoryDto dto, Guid tenantId);
        Task<BookCategoryDto> UpdateAsync(UpdateBookCategoryDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<object>> GetBooksAsync(Guid categoryId, Guid tenantId);
    }
}