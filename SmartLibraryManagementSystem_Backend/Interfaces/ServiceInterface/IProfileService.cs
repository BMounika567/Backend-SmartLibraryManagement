using SmartLibraryManagementSystem_Backend.DTOs.Profile;
namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface IProfileService
    {
        Task<ProfileDto> GetProfileAsync(Guid userId);
        Task<ProfileDto> UpdateProfileAsync(Guid userId, UpdateProfileDto dto);
        Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordDto dto);
        Task<bool> RequestPasswordResetAsync(ResetPasswordDto dto);
        Task<bool> ConfirmPasswordResetAsync(ConfirmResetPasswordDto dto);
    }
}