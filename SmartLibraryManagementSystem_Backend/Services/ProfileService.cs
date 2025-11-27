using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.DTOs.Profile;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class ProfileService : IProfileService
    {
        private readonly ContextClass _context;
        private readonly IEmailService _emailService;
        public ProfileService(ContextClass context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }
        public async Task<ProfileDto> GetProfileAsync(Guid userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
                throw new Exception("User not found");
            return new ProfileDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                LibraryMembershipId = user.LibraryMembershipId,
                PhoneNumber = user.PhoneNumber,
                ProfileImageUrl = user.ProfileImageUrl,
                Role = user.Role,
                CreatedDate = user.CreatedDate
            };
        }
        public async Task<ProfileDto> UpdateProfileAsync(Guid userId, UpdateProfileDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
                throw new Exception("User not found");
            user.Name = dto.Name;
            user.PhoneNumber = dto.PhoneNumber;
            user.ProfileImageUrl = dto.ProfileImageUrl;
            await _context.SaveChangesAsync();
            return await GetProfileAsync(userId);
        }
        public async Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
                throw new Exception("User not found");
            if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
                throw new Exception("Current password is incorrect");
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> RequestPasswordResetAsync(ResetPasswordDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                return true;
            var existingTokens = await _context.PasswordResetTokens
                .Where(t => t.UserId == user.Id && !t.IsUsed)
                .ToListAsync();
            _context.PasswordResetTokens.RemoveRange(existingTokens);
            var token = Guid.NewGuid().ToString();
            var resetToken = new PasswordResetToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = token,
                ExpiryDate = DateTime.UtcNow.AddHours(1),
                CreatedDate = DateTime.UtcNow
            };
            _context.PasswordResetTokens.Add(resetToken);
            await _context.SaveChangesAsync();
            await _emailService.SendPasswordResetEmailAsync(user.Email, user.Name, token);
            return true;
        }
        public async Task<bool> ConfirmPasswordResetAsync(ConfirmResetPasswordDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                throw new Exception("Invalid reset request");
            var resetToken = await _context.PasswordResetTokens
                .FirstOrDefaultAsync(t => t.UserId == user.Id && 
                                        t.Token == dto.ResetToken && 
                                        !t.IsUsed && 
                                        t.ExpiryDate > DateTime.UtcNow);
            if (resetToken == null)
                throw new Exception("Invalid or expired reset token");
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            resetToken.IsUsed = true;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}