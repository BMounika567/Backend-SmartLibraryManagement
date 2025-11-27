using SmartLibraryManagementSystem_Backend.DTOs.BookReturnRequest;
namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface IBookReturnRequestService
    {
        Task<IEnumerable<BookReturnRequestDto>> GetAllAsync(Guid tenantId);
        Task<BookReturnRequestDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<BookReturnRequestDto>> GetByUserIdAsync(Guid userId, Guid tenantId);
        Task<BookReturnRequestDto> CreateAsync(CreateBookReturnRequestDto dto, Guid userId, Guid tenantId);
        Task<BookReturnRequestDto> ProcessAsync(Guid id, ProcessReturnRequestDto dto, Guid librarianId);
    }
}