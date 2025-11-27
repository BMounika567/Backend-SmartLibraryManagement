using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SmartLibraryManagementSystem_Backend.Models.Base;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public class FinePayment : TenantEntity
    {
        [Required]
        public Guid UserId { get; set; }
        public virtual User User { get; set; }
        [Required]
        public Guid BookIssueId { get; set; }
        public virtual BookIssue BookIssue { get; set; }
        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }
        [StringLength(20)]
        public string PaymentMethod { get; set; } = "Offline";
        [StringLength(20)]
        public string Status { get; set; } = "Pending";
        public DateTime? PaymentDate { get; set; }
        [StringLength(100)]
        public string? TransactionId { get; set; }
        [StringLength(100)]
        public string? ReceiptId { get; set; }
        [StringLength(20)]
        public string? PaymentType { get; set; }
        public Guid? LibrarianId { get; set; }
        public virtual User? Librarian { get; set; }
        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
