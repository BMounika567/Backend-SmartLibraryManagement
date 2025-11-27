using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetUsersByLibraryAsync(Guid libraryId);
        Task<IEnumerable<UserDto>> GetPendingApprovalUsersAsync(Guid libraryId);
        Task<UserDto?> GetByIdAsync(Guid id);
        Task<User> ApproveUserAsync(Guid userId, Guid approvedBy);
        Task<User> RejectUserAsync(Guid userId, string reason, Guid rejectedBy);
        Task<UserDto> UpdateUserAsync(Guid userId, UpdateUserDto dto, Guid tenantId);
        Task DeleteUserAsync(Guid userId, Guid deletedBy, Guid tenantId);
    }
}