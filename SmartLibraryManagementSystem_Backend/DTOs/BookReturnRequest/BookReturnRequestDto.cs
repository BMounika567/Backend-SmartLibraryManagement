using System.ComponentModel.DataAnnotations;
namespace SmartLibraryManagementSystem_Backend.DTOs.BookReturnRequest
{
    public class BookReturnRequestDto
    {
        public Guid Id { get; set; }
        public Guid BookIssueId { get; set; }
        public string BookTitle { get; set; }
        public string BookAuthor { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string? ApprovedByLibrarianName { get; set; }
        public string? LibrarianNotes { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal? FineAmount { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
    }
    public class CreateBookReturnRequestDto
    {
        [Required]
        public Guid BookIssueId { get; set; }
    }
    public class ProcessReturnRequestDto
    {
        [Required]
        public bool Approve { get; set; }
        [StringLength(500)]
        public string? LibrarianNotes { get; set; }
    }
}