using SmartLibraryManagementSystem_Backend.DTOs.BookRequest;
namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface IBookRequestService
    {
        Task<IEnumerable<BookRequestDto>> GetAllAsync(Guid tenantId);
        Task<IEnumerable<BookRequestDto>> GetByUserIdAsync(Guid userId, Guid tenantId);
        Task<BookRequestDto?> GetByIdAsync(Guid id);
        Task<BookRequestDto> CreateAsync(CreateBookRequestDto dto, Guid userId, Guid tenantId);
        Task<BookRequestDto> ApproveAsync(string id, ApproveRejectBookRequestDto dto, Guid librarianId);
        Task<BookRequestDto> RejectAsync(string id, ApproveRejectBookRequestDto dto, Guid librarianId);
        Task<BookRequestDto> CompletePickupAsync(string id, Guid librarianId);
        Task<bool> CancelAsync(Guid id, Guid userId);
        Task ProcessExpiredRequestsAsync(Guid tenantId);
    }
}