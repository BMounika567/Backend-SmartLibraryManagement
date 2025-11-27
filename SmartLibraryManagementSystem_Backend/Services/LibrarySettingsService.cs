using AutoMapper;
using SmartLibraryManagementSystem_Backend.DTOs.LibrarySettings;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class LibrarySettingsService : ILibrarySettingsService
    {
        private readonly ILibrarySettingsRepository _repo;
        private readonly IMapper _mapper;
        public LibrarySettingsService(ILibrarySettingsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<LibrarySettingsDto?> GetByTenantIdAsync(Guid tenantId)
        {
            var settings = await _repo.GetByTenantIdAsync(tenantId);
            return settings != null ? _mapper.Map<LibrarySettingsDto>(settings) : null;
        }
        public async Task<LibrarySettingsDto> CreateAsync(CreateLibrarySettingsDto dto, Guid tenantId)
        {
            var existingSettings = await _repo.GetByTenantIdAsync(tenantId);
            if (existingSettings != null)
                throw new Exception("Settings already exist for this library");
            var settings = _mapper.Map<LibrarySettings>(dto);
            settings.TenantId = tenantId;
            settings.CreatedDate = DateTime.UtcNow;
            var created = await _repo.CreateAsync(settings);
            return _mapper.Map<LibrarySettingsDto>(created);
        }
        public async Task<LibrarySettingsDto> UpdateAsync(UpdateLibrarySettingsDto dto, Guid tenantId)
        {
            var existing = await _repo.GetByTenantIdAsync(tenantId)
                ?? throw new Exception("Library settings not found");
            if (dto.MaxBooksAllowed.HasValue)
                existing.MaxBooksAllowed = dto.MaxBooksAllowed.Value;
            if (dto.MaxDaysAllowed.HasValue)
                existing.MaxDaysAllowed = dto.MaxDaysAllowed.Value;
            if (dto.FinePerDay.HasValue)
                existing.FinePerDay = dto.FinePerDay.Value;
            if (dto.MembershipFee.HasValue)
                existing.MembershipFee = dto.MembershipFee.Value;
            existing.UpdatedDate = DateTime.UtcNow;
            var updated = await _repo.UpdateAsync(existing);
            return _mapper.Map<LibrarySettingsDto>(updated);
        }
        public async Task<bool> DeleteAsync(Guid tenantId)
        {
            return await _repo.DeleteAsync(tenantId);
        }
    }
}