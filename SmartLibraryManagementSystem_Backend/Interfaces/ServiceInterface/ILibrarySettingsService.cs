using SmartLibraryManagementSystem_Backend.DTOs.LibrarySettings;
namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface ILibrarySettingsService
    {
        Task<LibrarySettingsDto?> GetByTenantIdAsync(Guid tenantId);
        Task<LibrarySettingsDto> CreateAsync(CreateLibrarySettingsDto dto, Guid tenantId);
        Task<LibrarySettingsDto> UpdateAsync(UpdateLibrarySettingsDto dto, Guid tenantId);
        Task<bool> DeleteAsync(Guid tenantId);
    }
}