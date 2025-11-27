using SmartLibraryManagementSystem_Backend.DTOs.LibraryRegistration;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface ILibraryRegistrationService
    {
        Task<LibraryRegistrationRequest> SubmitRegistrationAsync(LibraryRegistrationDto dto);
        Task<IEnumerable<LibraryRegistrationResponseDto>> GetPendingRequestsAsync();
        Task<LibraryRegistrationResponseDto> ApproveRequestAsync(Guid requestId, Guid approvedBy);
        Task<LibraryRegistrationResponseDto> RejectRequestAsync(Guid requestId, string reason, Guid rejectedBy);
        Task<IEnumerable<LibraryRegistrationResponseDto>> GetAllAsync();
        Task<LibraryRegistrationResponseDto> GetByIdAsync(Guid id);
        Task<bool> DeleteAsync(Guid id);
    }
}