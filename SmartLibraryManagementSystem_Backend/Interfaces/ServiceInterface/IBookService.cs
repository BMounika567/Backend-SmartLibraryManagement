using SmartLibraryManagementSystem_Backend.DTOs.Book;
namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetAllAsync();
        Task<IEnumerable<BookDto>> GetAllAsync(Guid tenantId);
        Task<BookDto> GetByIdAsync(Guid id);
        Task<BookDto> CreateAsync(CreateBookDto dto);
        Task<BookDto> CreateAsync(CreateBookDto dto, Guid tenantId);
        Task<BookDto> UpdateAsync(UpdateBookDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}