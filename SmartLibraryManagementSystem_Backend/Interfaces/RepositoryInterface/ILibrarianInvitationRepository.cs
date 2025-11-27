using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface ILibrarianInvitationRepository
    {
        Task<IEnumerable<LibrarianInvitation>> GetAllAsync();
        Task<IEnumerable<LibrarianInvitation>> GetAllAsync(Guid tenantId);
        Task<LibrarianInvitation?> GetByIdAsync(Guid id);
        Task<LibrarianInvitation?> GetByInvitationCodeAsync(string invitationCode);
        Task<LibrarianInvitation?> GetByEmailAsync(string email, Guid tenantId);
        Task<LibrarianInvitation> CreateAsync(LibrarianInvitation invitation);
        Task<LibrarianInvitation> UpdateAsync(LibrarianInvitation invitation);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<LibrarianInvitation>> GetActiveInvitationsAsync(Guid tenantId);
        Task<IEnumerable<LibrarianInvitation>> GetExpiredInvitationsAsync(Guid tenantId);
    }
}