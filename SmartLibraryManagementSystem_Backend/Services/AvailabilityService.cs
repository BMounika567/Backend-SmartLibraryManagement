using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class AvailabilityService : IAvailabilityService
    {
        private readonly IAvailabilityRepository _availabilityRepository;
        public AvailabilityService(IAvailabilityRepository availabilityRepository)
        {
            _availabilityRepository = availabilityRepository;
        }
        public async Task<BookAvailabilityDto?> GetBookAvailabilityAsync(Guid bookId, Guid tenantId)
        {
            return await _availabilityRepository.GetBookAvailabilityAsync(bookId, tenantId);
        }
        public async Task<IEnumerable<BookAvailabilityDto>> GetAvailableBooksAsync(Guid tenantId)
        {
            return await _availabilityRepository.GetAvailableBooksAsync(tenantId);
        }
        public async Task<IEnumerable<BookAvailabilityDto>> GetUnavailableBooksAsync(Guid tenantId)
        {
            return await _availabilityRepository.GetUnavailableBooksAsync(tenantId);
        }
        public async Task<AvailabilitySummaryDto> GetAvailabilitySummaryAsync(Guid tenantId)
        {
            return await _availabilityRepository.GetAvailabilitySummaryAsync(tenantId);
        }
    }
}