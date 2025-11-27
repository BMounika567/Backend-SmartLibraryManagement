using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class LibrarySettingsRepository : ILibrarySettingsRepository
    {
        private readonly ContextClass _context;
        public LibrarySettingsRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<LibrarySettings?> GetByTenantIdAsync(Guid tenantId)
        {
            return await _context.LibrarySettings
                .FirstOrDefaultAsync(ls => ls.TenantId == tenantId);
        }
        public async Task<LibrarySettings> CreateAsync(LibrarySettings settings)
        {
            _context.LibrarySettings.Add(settings);
            await _context.SaveChangesAsync();
            return settings;
        }
        public async Task<LibrarySettings> UpdateAsync(LibrarySettings settings)
        {
            _context.LibrarySettings.Update(settings);
            await _context.SaveChangesAsync();
            return settings;
        }
        public async Task<bool> DeleteAsync(Guid tenantId)
        {
            var settings = await GetByTenantIdAsync(tenantId);
            if (settings == null) return false;
            _context.LibrarySettings.Remove(settings);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}