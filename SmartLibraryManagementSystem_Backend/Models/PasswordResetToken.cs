using System.ComponentModel.DataAnnotations;
using SmartLibraryManagementSystem_Backend.Models.Base;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public class PasswordResetToken : BaseEntity
    {
        [Required]
        public Guid UserId { get; set; }
        public User User { get; set; }
        [Required]
        public string Token { get; set; } = string.Empty;
        [Required]
        public DateTime ExpiryDate { get; set; }
        public bool IsUsed { get; set; } = false;
    }
}