using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(Guid id);
        Task<User> CreateAsync(User user);
        Task<bool> EmailExistsAsync(string email);
        Task<Library?> GetLibraryByDomainAsync(string domain);
        Task<Library?> GetLibraryByCodeAsync(string code);
        Task<User?> GetByEmailAndLibraryAsync(string email, Guid libraryId);
        Task<IEnumerable<User>> GetUsersByLibraryAsync(Guid libraryId);
        Task<IEnumerable<User>> GetPendingApprovalUsersAsync(Guid libraryId);
        Task<User> ApproveUserAsync(Guid userId, Guid approvedBy);
        Task<User> RejectUserAsync(Guid userId, string reason, Guid rejectedBy);
        Task<User> UpdateAsync(User user);
        Task DeleteUserAsync(Guid userId, Guid deletedBy, Guid tenantId);
    }
}