using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SmartLibraryManagementSystem_Backend.Models.Base;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public class User : TenantEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, MaxLength(120)]
        public string Email { get; set; }
        [Required]
        public string PasswordHash { get; set; }
        [MaxLength(50)]
        public string LibraryMembershipId { get; set; }
        [MaxLength(50)]
        public string? StudentId { get; set; }
        [StringLength(15)]
        public string? PhoneNumber { get; set; }
        [MaxLength(300)]
        public string? ProfileImageUrl { get; set; }
        [StringLength(30)]
        [Required]
        public string Role { get; set; }
        public bool IsApprovedByAdmin { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public Guid? ApprovedBy { get; set; }
        public string? RejectionReason { get; set; }
        [ForeignKey("TenantId")]
        public Library Library { get; set; }
        public ICollection<BookIssue> BookIssues { get; set; } = new List<BookIssue>();
        public ICollection<BookReservation> BookReservations { get; set; } = new List<BookReservation>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
        public ICollection<FinePayment> FinePayments { get; set; } = new List<FinePayment>();
    }
}
