using SmartLibraryManagementSystem_Backend.DTOs;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface IAvailabilityRepository
    {
        Task<BookAvailabilityDto?> GetBookAvailabilityAsync(Guid bookId, Guid tenantId);
        Task<IEnumerable<BookAvailabilityDto>> GetAvailableBooksAsync(Guid tenantId);
        Task<IEnumerable<BookAvailabilityDto>> GetUnavailableBooksAsync(Guid tenantId);
        Task<AvailabilitySummaryDto> GetAvailabilitySummaryAsync(Guid tenantId);
    }
}