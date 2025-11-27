using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.Models
{
    public class BookReturnRequest
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public Guid BookIssueId { get; set; }
        public BookIssue BookIssue { get; set; }
        [Required]
        public Guid UserId { get; set; }
        public User User { get; set; }
        [Required]
        public Guid TenantId { get; set; }
        public DateTime RequestDate { get; set; }
        public BookReturnRequestStatus Status { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public Guid? ApprovedByLibrarianId { get; set; }
        public User? ApprovedByLibrarian { get; set; }
        public string? LibrarianNotes { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal? FineAmount { get; set; }
        public DateTime CreatedDate { get; set; }
    }
    public enum BookReturnRequestStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2,
        Completed = 3
    }
}