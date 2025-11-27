using SmartLibraryManagementSystem_Backend.DTOs.LibrarianInvitation;
namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface ILibrarianInvitationService
    {
        Task<IEnumerable<LibrarianInvitationDto>> GetAllAsync();
        Task<IEnumerable<LibrarianInvitationDto>> GetAllAsync(Guid tenantId);
        Task<LibrarianInvitationDto> GetByIdAsync(Guid id);
        Task<LibrarianInvitationDto?> GetByInvitationCodeAsync(string invitationCode);
        Task<LibrarianInvitationDto> CreateAsync(CreateLibrarianInvitationDto dto);
        Task<LibrarianInvitationDto> CreateAsync(CreateLibrarianInvitationDto dto, Guid tenantId, Guid createdBy);
        Task<LibrarianInvitationDto> UpdateAsync(UpdateLibrarianInvitationDto dto);
        Task<LibrarianInvitationDto> UseInvitationAsync(UseInvitationDto dto);
        Task<LibrarianInvitationDto> ResendInvitationAsync(ResendInvitationDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<LibrarianInvitationDto>> GetActiveInvitationsAsync(Guid tenantId);
        Task<IEnumerable<LibrarianInvitationDto>> GetExpiredInvitationsAsync(Guid tenantId);
    }
}