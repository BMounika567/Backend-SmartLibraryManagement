using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface ILibrarySettingsRepository
    {
        Task<LibrarySettings?> GetByTenantIdAsync(Guid tenantId);
        Task<LibrarySettings> CreateAsync(LibrarySettings settings);
        Task<LibrarySettings> UpdateAsync(LibrarySettings settings);
        Task<bool> DeleteAsync(Guid tenantId);
    }
}