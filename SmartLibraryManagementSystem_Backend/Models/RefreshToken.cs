using SmartLibraryManagementSystem_Backend.Models.Base;
using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public class RefreshToken : BaseEntity
    {
        [Required]
        public string Token { get; set; }
        [Required]
        public Guid UserId { get; set; }
        [Required]
        public DateTime ExpiresAt { get; set; }
        public bool IsRevoked { get; set; }
        public User User { get; set; }
    }
}