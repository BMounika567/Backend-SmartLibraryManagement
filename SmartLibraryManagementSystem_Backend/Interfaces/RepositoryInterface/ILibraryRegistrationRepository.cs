using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface ILibraryRegistrationRepository
    {
        Task<LibraryRegistrationRequest> CreateAsync(LibraryRegistrationRequest request);
        Task<LibraryRegistrationRequest?> GetByIdAsync(Guid id);
        Task<IEnumerable<LibraryRegistrationRequest>> GetPendingRequestsAsync();
        Task<IEnumerable<LibraryRegistrationRequest>> GetAllAsync();
        Task<LibraryRegistrationRequest> UpdateAsync(LibraryRegistrationRequest request);
        Task<bool> DeleteAsync(Guid id);
    }
}