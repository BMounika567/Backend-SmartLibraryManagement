using System.ComponentModel.DataAnnotations;
using SmartLibraryManagementSystem_Backend.Models.Base;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public class Notification : TenantEntity
    {
        [Required]
        public Guid UserId { get; set; }
        public virtual User User { get; set; }
        [StringLength(200)]
        public string Message { get; set; }
        public bool IsEmailSent { get; set; } = false;
        public bool IsSmsEnabled { get; set; } = false;
        public bool IsSmsDelivered { get; set; } = false;
        public DateTime? SentDate { get; set; }
        public DateTime? SmsDeliveredDate { get; set; }
    }
}
