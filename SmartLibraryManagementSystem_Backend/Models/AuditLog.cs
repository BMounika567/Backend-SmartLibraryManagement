using System.ComponentModel.DataAnnotations;
using SmartLibraryManagementSystem_Backend.Models.Base;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public class AuditLog : TenantEntity
    {
        [StringLength(100)]
        public string Action { get; set; } = string.Empty;
        [StringLength(100)]
        public string EntityType { get; set; } = string.Empty;
        public Guid? EntityId { get; set; }
        public Guid? PerformedBy { get; set; }
        public virtual User? User { get; set; }
        public DateTime Timestamp { get; set; }
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        [StringLength(500)]
        public string? Details { get; set; }
    }
}
