using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface ILibraryRepository
    {
        Task<Library?> GetByIdAsync(Guid id);
        Task<Library?> GetByCodeAsync(string code);
        Task<IEnumerable<Library>> GetAllAsync();
        Task<Library> CreateAsync(Library library);
        Task<Library> UpdateAsync(Library library);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> CodeExistsAsync(string code);
        Task<int> GetUserCountAsync(Guid libraryId);
        Task<int> GetBookCountAsync(Guid libraryId);
    }
}
