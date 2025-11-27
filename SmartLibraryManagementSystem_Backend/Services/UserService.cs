using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<IEnumerable<UserDto>> GetUsersByLibraryAsync(Guid libraryId)
        {
            var users = await _userRepository.GetUsersByLibraryAsync(libraryId);
            return users.Select(u => new UserDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                LibraryMembershipId = u.LibraryMembershipId,
                PhoneNumber = u.PhoneNumber,
                Role = u.Role,
                IsApprovedByAdmin = u.IsApprovedByAdmin,
                ApprovedDate = u.ApprovedDate,
                RejectionReason = u.RejectionReason,
                CreatedDate = u.CreatedDate
            });
        }
        public async Task<IEnumerable<UserDto>> GetPendingApprovalUsersAsync(Guid libraryId)
        {
            var users = await _userRepository.GetPendingApprovalUsersAsync(libraryId);
            return users.Select(u => new UserDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                LibraryMembershipId = u.LibraryMembershipId,
                PhoneNumber = u.PhoneNumber,
                Role = u.Role,
                IsApprovedByAdmin = u.IsApprovedByAdmin,
                CreatedDate = u.CreatedDate
            });
        }
        public async Task<UserDto?> GetByIdAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return null;
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                LibraryMembershipId = user.LibraryMembershipId,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role,
                IsApprovedByAdmin = user.IsApprovedByAdmin,
                ApprovedDate = user.ApprovedDate,
                RejectionReason = user.RejectionReason,
                CreatedDate = user.CreatedDate
            };
        }
        public async Task<User> ApproveUserAsync(Guid userId, Guid approvedBy)
        {
            return await _userRepository.ApproveUserAsync(userId, approvedBy);
        }
        public async Task<User> RejectUserAsync(Guid userId, string reason, Guid rejectedBy)
        {
            return await _userRepository.RejectUserAsync(userId, reason, rejectedBy);
        }
        public async Task<UserDto> UpdateUserAsync(Guid userId, UpdateUserDto dto, Guid tenantId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || user.TenantId != tenantId)
                throw new Exception("User not found");
            user.Name = dto.Name;
            user.PhoneNumber = dto.PhoneNumber;
            user.UpdatedDate = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                LibraryMembershipId = user.LibraryMembershipId,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role,
                IsApprovedByAdmin = user.IsApprovedByAdmin,
                ApprovedDate = user.ApprovedDate,
                CreatedDate = user.CreatedDate
            };
        }
        public async Task DeleteUserAsync(Guid userId, Guid deletedBy, Guid tenantId)
        {
            await _userRepository.DeleteUserAsync(userId, deletedBy, tenantId);
        }
    }
}