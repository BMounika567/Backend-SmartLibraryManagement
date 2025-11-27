using System.ComponentModel.DataAnnotations;
using SmartLibraryManagementSystem_Backend.Models.Base;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public class LibrarianInvitation : TenantEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, MaxLength(120)]
        public string Email { get; set; }
        [Required, MaxLength(10)]
        public string InvitationCode { get; set; }
        public bool IsUsed { get; set; } = false;
        public DateTime ExpiresAt { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UsedAt { get; set; }
    }
}