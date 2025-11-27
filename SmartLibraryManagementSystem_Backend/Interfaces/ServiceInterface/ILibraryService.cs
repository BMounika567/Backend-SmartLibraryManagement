using SmartLibraryManagementSystem_Backend.DTOs;
namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface ILibraryService
    {
        Task<LibraryDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<LibraryDto>> GetAllAsync();
        Task<LibraryDto> CreateAsync(CreateLibraryDto dto);
        Task<LibraryDto> UpdateAsync(Guid id, UpdateLibraryDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
