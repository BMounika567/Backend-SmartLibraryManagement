using SmartLibraryManagementSystem_Backend.Models.Base;
using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public class BookRequest : TenantEntity
    {
        [Required]
        public Guid BookId { get; set; }
        public Book Book { get; set; }
        [Required]
        public Guid UserId { get; set; }
        public User User { get; set; }
        [Required]
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;
        public DateTime? ApprovalDate { get; set; }
        public DateTime? PickupDeadline { get; set; }
        public DateTime? PickupDate { get; set; }
        [Required]
        public BookRequestStatus Status { get; set; } = BookRequestStatus.Pending;
        public string? LibrarianNotes { get; set; }
        public Guid? ApprovedByLibrarianId { get; set; }
        public User? ApprovedByLibrarian { get; set; }
        public Guid? BookIssueId { get; set; }
        public BookIssue? BookIssue { get; set; }
    }
    public enum BookRequestStatus
    {
        Pending = 0,
        Approved = 1,
        PendingPickup = 2,
        Issued = 3,
        Rejected = 4,
        Expired = 5,
        Cancelled = 6
    }
}