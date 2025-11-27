using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.DTOs.LibrarianInvitation
{
    public class LibrarianInvitationDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string InvitationCode { get; set; }
        public bool IsUsed { get; set; }
        public DateTime ExpiresAt { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UsedAt { get; set; }
        public bool IsExpired => !IsUsed && DateTime.UtcNow > ExpiresAt;
        public bool IsActive => !IsUsed && DateTime.UtcNow <= ExpiresAt;
        public int DaysUntilExpiry => IsActive ? Math.Max(0, (ExpiresAt - DateTime.UtcNow).Days) : 0;
        public DateTime CreatedDate { get; set; }
    }
    public class CreateLibrarianInvitationDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(120, ErrorMessage = "Email cannot exceed 120 characters")]
        public string Email { get; set; }
        public int ExpiryDays { get; set; } = 7;
    }
    public class UpdateLibrarianInvitationDto
    {
        [Required]
        public Guid Id { get; set; }
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string? Name { get; set; }
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(120, ErrorMessage = "Email cannot exceed 120 characters")]
        public string? Email { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }
    public class UseInvitationDto
    {
        [Required(ErrorMessage = "Invitation code is required")]
        [StringLength(10, ErrorMessage = "Invitation code cannot exceed 10 characters")]
        public string InvitationCode { get; set; }
    }
    public class ResendInvitationDto
    {
        [Required]
        public Guid InvitationId { get; set; }
        public int ExpiryDays { get; set; } = 7;
    }
    public class LibrarianRegistrationDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(120, ErrorMessage = "Email cannot exceed 120 characters")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Invitation code is required")]
        [StringLength(10, ErrorMessage = "Invitation code cannot exceed 10 characters")]
        public string InvitationCode { get; set; }
        [StringLength(15, ErrorMessage = "Phone cannot exceed 15 characters")]
        public string? Phone { get; set; }
    }
}