using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SmartLibraryManagementSystem_Backend.Models.Base;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public class BookIssue : TenantEntity
    {
        [Required]
        public Guid BookCopyId { get; set; }
        [ForeignKey("BookCopyId")]
        public virtual BookCopy BookCopy { get; set; }
        [Required]
        public Guid UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
        public DateTime IssueDate { get; set; } = DateTime.UtcNow;
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool IsReturned { get; set; } = false;
        [Column(TypeName = "decimal(10,2)")]
        public decimal FineAmount { get; set; } = 0;
        [StringLength(50)]
        public string IssueType { get; set; } = "Direct";
        public ICollection<FinePayment> FinePayments { get; set; } = new List<FinePayment>();
    }
}
